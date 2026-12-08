"""Runs an Apps question's tests with the commands the app uses, for verify's checks: on a Mac, or on Linux with bubblewrap.

    python3 jobs/verify/apps_run.py STACK PROJECT_DIR TEST_FILE...      prints the report

`run(stack, project_dir, test_files)` returns the report as a dict, in the app's AppReport shape: compiled, compileErrors, tests
(id, passed, message, file, line, ms, output), outcome (finished, timedOut, outOfMemory, crashed, unavailable), message, compileMs,
runMs, output (the run's whole output, without the runtime's own noise, as FrameworkRun cuts it).
The project is copied to a fresh folder first, so the run leaves nothing in it. Packages come from formats/stacks.json, downloaded
once into ~/.cache/opengrind-packages and checked by size and SHA-256. The run is sandboxed as the app's is (no network, writes only
in its folder, no new process during the tests): sandbox-exec on a Mac, bwrap and a seccomp filter on Linux. Standard library only.
"""
import hashlib, json, os, platform, re, shutil, struct, subprocess, sys, tarfile, tempfile, time, urllib.request, zipfile
import xml.etree.ElementTree as ET
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
STACKS = ROOT / "formats" / "stacks.json"
HARNESS = ROOT / "shared" / "harness" / "apps"
CACHE = Path(os.environ.get("OPENGRIND_PACKAGES", Path.home() / ".cache" / "opengrind-packages"))
SANDBOX = "/usr/bin/sandbox-exec"
BWRAP = shutil.which("bwrap") if sys.platform.startswith("linux") else None


def stack_of(stack_id):
    stacks = json.loads(STACKS.read_text())["stacks"]
    return next(s for s in stacks if s["id"] == stack_id)


# Packages: the same layout and ready marker as the app's PackageStore.

def list_hash(stack):
    text = "".join(f"{p['sha256']}  {p.get('path') or p['file']}\n" for p in stack["packages"])
    return hashlib.sha256(text.encode()).hexdigest()


def packages(stack):
    """The stack's unpacked packages: jars/, site/ or node_modules/ under the returned folder."""
    digest = list_hash(stack)
    folder = CACHE / stack["id"] / digest[:16]
    if (folder / "ready").exists() and (folder / "ready").read_text().strip() == digest:
        return folder
    staging = Path(tempfile.mkdtemp(prefix=".partial-", dir=CACHE.mkdir(parents=True, exist_ok=True) or CACHE))
    downloads = CACHE / "downloads"
    downloads.mkdir(exist_ok=True)
    for package in stack["packages"]:
        file = downloads / f"{package['sha256'][:16]}-{package['file']}"
        if not file.exists() or file.stat().st_size != package["size"] or hashlib.sha256(file.read_bytes()).hexdigest() != package["sha256"]:
            request = urllib.request.Request(package["upstream"], headers={"User-Agent": "opengrind-verify"})
            data = urllib.request.urlopen(request, timeout=300).read()
            if len(data) != package["size"] or hashlib.sha256(data).hexdigest() != package["sha256"]:
                raise RuntimeError(f"{package['file']} didn't match its size and SHA-256")
            file.write_bytes(data)
        unpack(stack["language"], package, file, staging)
    (staging / "ready").write_text(digest)
    folder.parent.mkdir(parents=True, exist_ok=True)
    if folder.exists():
        shutil.rmtree(folder)
    try:
        staging.rename(folder)
    except OSError:  # another run got there first
        shutil.rmtree(staging, ignore_errors=True)
    return folder


def unpack(language, package, file, into):
    if language == "java":
        (into / "jars").mkdir(exist_ok=True)
        shutil.copyfile(file, into / "jars" / package["file"])
    elif language == "python":
        with zipfile.ZipFile(file) as z:
            z.extractall(into / "site")
    else:
        target = into / package["path"]
        with tempfile.TemporaryDirectory(dir=into) as work, tarfile.open(file) as t:
            t.extractall(work, filter="data")
            (top,) = [p for p in Path(work).iterdir()]
            target.parent.mkdir(parents=True, exist_ok=True)
            if target.exists():  # a nested package unpacked first
                for entry in top.iterdir():
                    if not (target / entry.name).exists():
                        entry.rename(target / entry.name)
            else:
                top.rename(target)


# The run.

def runtime(language):
    """This Mac's runtime for a language: (program, compiler, version) or None."""
    if language == "java":
        homes = [os.environ.get("JAVA_HOME", ""), "/opt/homebrew/opt/openjdk/libexec/openjdk.jdk/Contents/Home"]
        for home in homes:
            if home and Path(home, "bin", "javac").exists():
                out = subprocess.run([f"{home}/bin/java", "-version"], capture_output=True, text=True).stderr
                return f"{home}/bin/java", f"{home}/bin/javac", re.search(r'version "([^"]+)"', out).group(1)
        found = shutil.which("javac")   # Linux: the JDK on PATH
        if found:
            home = Path(found).resolve().parents[1]
            out = subprocess.run([str(home / "bin/java"), "-version"], capture_output=True, text=True).stderr
            return str(home / "bin/java"), str(home / "bin/javac"), re.search(r'version "([^"]+)"', out).group(1)
        return None
    name = "python3" if language == "python" else "node"
    program = shutil.which(name, path="/opt/homebrew/bin:/usr/local/bin:" + os.environ.get("PATH", ""))
    if not program:
        return None
    flag = ["-c", "import platform; print(platform.python_version())"] if language == "python" else ["--version"]
    version = subprocess.run([program, *flag], capture_output=True, text=True).stdout.strip().lstrip("v")
    return program, None, version


def meets(version, minimum):
    have = [int(n) for n in re.findall(r"\d+", version)]
    if have and have[0] == 1 and len(have) > 1:  # Java's 1.8
        have = have[1:]
    want = [int(n) for n in minimum.split(".")]
    return have[: len(want)] >= want


def profile(folder, allow_fork):
    rules = ["(version 1)", "(allow default)", "(deny network*)", "(deny file-write*)",
             f'(allow file-write* (subpath "{folder}") (literal "/dev/null") (literal "/dev/dtracehelper"))']
    if not allow_fork:
        rules.append("(deny process-fork)")
    return "\n".join(rules)


# Linux: a seccomp filter that refuses a new process and lets threads through, as the Mac profile's (deny process-fork) does.
# A thread is a clone with CLONE_THREAD; clone3 hides its flags in memory, so it answers ENOSYS and the C library falls back to clone.
_ARCHES = {"aarch64": (0xC00000B7, 220, ()), "x86_64": (0xC000003E, 56, (57, 58))}   # audit arch, clone, fork and vfork


def no_fork_filter():
    """The BPF program bwrap --seccomp reads, or None on an architecture not listed."""
    arch = _ARCHES.get(platform.machine())
    if not arch:
        return None
    audit, clone, forks = arch
    allow, refuse, nosys = 0x7FFF0000, 0x00050000 | 1, 0x00050000 | 38   # SECCOMP_RET_ALLOW, ERRNO(EPERM), ERRNO(ENOSYS)
    ld, jeq, jset, ret = 0x20, 0x15, 0x45, 0x06
    prog = [(ld, 0, 0, 4), (jeq, 1, 0, audit), (ret, 0, 0, allow), (ld, 0, 0, 0), (jeq, 0, 1, 435), (ret, 0, 0, nosys)]
    for nr in forks:
        prog += [(jeq, 0, 1, nr), (ret, 0, 0, refuse)]
    prog += [(jeq, 1, 0, clone), (ret, 0, 0, allow), (ld, 0, 0, 16), (jset, 0, 1, 0x00010000), (ret, 0, 0, allow), (ret, 0, 0, refuse)]
    return b"".join(struct.pack("=HBBI", *i) for i in prog)


def bwrap_command(folder, filter_fd, command):
    """bwrap with the Mac profile's walls: everything read-only but the folder and /dev, no network; with a file descriptor, the
    seccomp filter read from it as well."""
    walls = [BWRAP, "--ro-bind", "/", "/", "--dev", "/dev", "--proc", "/proc", "--bind", str(folder), str(folder),
             "--unshare-net", "--unshare-ipc", "--die-with-parent", "--chdir", str(folder)]
    if filter_fd is not None:
        walls += ["--seccomp", str(filter_fd)]
    return [*walls, *command]


def launch(command, folder, timeout_ms, allow_fork, env, log):
    environment = {"PATH": "/usr/bin:/bin:/usr/sbin:/sbin", "HOME": str(folder), "TMPDIR": str(folder) + "/", "LANG": "en_US.UTF-8",
                   "LC_ALL": "en_US.UTF-8", **env}
    started = time.monotonic()
    with open(log, "wb") as out, tempfile.TemporaryFile() as program:
        fds = ()
        if Path(SANDBOX).exists():
            full = [SANDBOX, "-p", profile(folder, allow_fork), *command]
        elif BWRAP:
            blocked = None if allow_fork else no_fork_filter()
            if blocked:
                program.write(blocked)
                program.seek(0)
                fds = (program.fileno(),)
            full = bwrap_command(folder, fds[0] if fds else None, command)
        else:
            full = command
        try:
            process = subprocess.run(full, cwd=folder, env=environment, stdout=out, stderr=subprocess.STDOUT, timeout=timeout_ms / 1000, pass_fds=fds)
            code = process.returncode
        except subprocess.TimeoutExpired:
            code = None
    return code, (time.monotonic() - started) * 1000


def project_files(folder):
    return sorted(str(p.relative_to(folder)) for p in folder.rglob("*") if p.is_file() and ".opengrind" not in p.parts)


JAVAC_ERROR = re.compile(r"^(.+\.java):(\d+): error: (.*)$")


def java_compile_errors(log):
    errors = []
    for line in log.splitlines():
        found = JAVAC_ERROR.match(line)
        if found:
            errors.append({"file": found.group(1), "line": int(found.group(2)), "message": found.group(3)})
    return errors


def argfile_line(path):
    return '"' + str(path).replace("\\", "\\\\").replace('"', '\\"') + '"'


def java_frame_place(trace, files):
    """The first frame of a stack trace in a project file: (file, line)."""
    for found in re.finditer(r"at ([\w$.]+)\.[\w$<>]+\(([\w$]+\.java):(\d+)\)", trace):
        cls = found.group(1).split("$")[0]
        tail = cls.replace(".", "/").rsplit("/", 1)[0] + "/" + found.group(2) if "." in cls else found.group(2)
        for name in files:
            if name.endswith("/" + tail) or name == tail:
                return name, int(found.group(3))
    return None, None


def java_failure_message(kind, message, trace):
    """The exception's own message, cut, and the root cause's when there is one: a context that didn't load says why at the end."""
    first = message.split("\n", 1)[0]
    text = f"{kind.rsplit('.', 1)[-1]}: {first}" if kind else first
    if len(text) > 500:
        text = text[:500] + "…"
    causes = re.findall(r"^Caused by: (.+)$", trace, re.M)
    if causes:
        text += "\nCaused by: " + causes[-1][:1000]
    return text


def junit_header(block):
    lines = [line for line in block.splitlines() if line.strip()]
    return bool(lines) and all(line.startswith(("unique-id: ", "display-name: ")) for line in lines)


def junit_tests(reports, files):
    tests = []
    for xml in sorted(reports.glob("*.xml")):
        for case in ET.parse(xml).getroot().iter("testcase"):
            cls = case.get("classname", "")
            name = re.sub(r"\(.*\)$", "", case.get("name", ""))
            record = {"id": f"{cls.rsplit('.', 1)[-1]}.{name}", "passed": True, "ms": round(float(case.get("time", "0")) * 1000, 3)}
            problem = case.find("failure")
            if problem is None:
                problem = case.find("error")
            if problem is not None:
                record["passed"] = False
                record["message"] = java_failure_message(problem.get("type", ""), problem.get("message") or "", problem.text or "")
                file, line = java_frame_place(problem.text or "", files)
                if file:
                    record["file"], record["line"] = file, line
            elif case.find("skipped") is not None:
                skipped = case.find("skipped").get("message")
                record["message"] = "Skipped" + (f": {skipped}" if skipped else "")
            blocks = [(b.text or "").strip("\n") for b in case if b.tag in ("system-out", "system-err") and not junit_header(b.text or "")]
            printed = "\n".join(b for b in blocks if b)
            if (text := output(printed, "java", TEST_OUTPUT)):
                record["output"] = text
            tests.append(record)
    return tests


# What the code printed: the same rules as FrameworkRun's withoutNoise and cut.

TEST_OUTPUT = (200, 16 << 10)
RUN_OUTPUT = (2000, 128 << 10)
JAVA_WARNINGS = ("sun.misc.Unsafe", "final field", "Final field", "final-field", "Java agent", "-javaagent", "EnableDynamicAgentLoading",
                 "serviceability tool", "native access", "--enable-native-access", "Restricted methods", "restricted method",
                 "Please consider reporting this to the maintainers")
SPRING_SET_UP = re.compile(r"^\d\d:\d\d:\d\d\.\d{3} \[[^\]]*\] (TRACE|DEBUG|INFO) org\.springframework\.")


def without_noise(text, language):
    lines = text.replace("\r\n", "\n").split("\n")
    if language == "java":
        ends = [i for i, line in enumerate(lines) if line.startswith("Test run finished after ")]
        if ends:
            failures = [i for i, line in enumerate(lines[: ends[-1]]) if line.startswith("Failures (") and line.endswith("):")]
            lines = lines[: failures[-1] if failures else ends[-1]]
        lines = [line for line in lines
                 if not ((line.startswith("OpenJDK ") or line.startswith("Java HotSpot(TM) ")) and " VM warning: " in line)
                 and not (line.startswith("WARNING: ") and any(w in line for w in JAVA_WARNINGS))
                 and not SPRING_SET_UP.match(line)]
        lines = collapsing_mock_mvc(lines)
    elif language == "python":
        lines = [line for line in lines if not line.startswith("System check identified no issues (")]
    elif language == "javascript":
        kept, after = [], False
        for line in lines:
            warning = line.startswith("(node:") and ") ExperimentalWarning: " in line
            if not (warning or (after and line.startswith("(Use `node --trace-warnings"))):
                kept.append(line)
            after = warning
        lines = kept
    return "\n".join(lines)


def mock_mvc_line(status, body):
    line = "MockMvc response: status " + (status or "?")
    if body:
        line += ", body " + (body[:300] + "…" if len(body) > 300 else body)
    return line


def collapsing_mock_mvc(lines):
    """MockMvc's dump of a failed request, from MockHttpServletRequest: to the response's Cookies = […], as one line."""
    out, in_dump, in_response, status, body = [], False, False, "", ""
    for line in lines:
        text = line.strip(" \t")
        if text == "MockHttpServletRequest:":
            if in_dump:
                out.append(mock_mvc_line(status, body))
            in_dump, in_response, status, body = True, False, "", ""
            continue
        if not in_dump:
            out.append(line)
            continue
        if text == "MockHttpServletResponse:":
            in_response = True
        elif in_response and text.startswith("Status = "):
            status = text[len("Status = "):]
        elif in_response and text.startswith("Body = "):
            body = text[len("Body = "):]
        elif in_response and text.startswith("Cookies = "):
            out.append(mock_mvc_line(status, body))
            in_dump = in_response = False
    if in_dump:
        out.append(mock_mvc_line(status, body))
    return out


def cut(text, max_lines, max_bytes):
    lines = [line[:-1] if line.endswith("\r") else line for line in text.split("\n")]
    while lines and not lines[0].strip():
        lines.pop(0)
    while lines and not lines[-1].strip():
        lines.pop()
    if not lines:
        return None
    kept, size, partial = [], 0, False
    for line in lines:
        if len(kept) >= max_lines:
            break
        n = len(line.encode()) + 1
        if size + n > max_bytes:
            part = ""
            for ch in line:
                if size + len(part.encode()) + len(ch.encode()) + 1 > max_bytes:
                    break
                part += ch
            if part:
                kept.append(part + "…")
                partial = True
            break
        kept.append(line)
        size += n
    left = len(lines) - len(kept) + (1 if partial else 0)
    out = "\n".join(kept)
    return out if left == 0 else out + f"\n[… {left} more {'line' if left == 1 else 'lines'} not shown]"


def output(text, language, limits):
    return cut(without_noise(text, language), *limits)


def java_packages(files):
    """The project's packages, at most two names deep: src/main/java/com/clinic/web/A.java → com.clinic."""
    found = set()
    for f in files:
        if f.startswith("src/main/java/") and f.endswith(".java"):
            folders = f[len("src/main/java/"):].split("/")[:-1]
            if folders:
                found.add(".".join(folders[:2]))
    return sorted(found)


def java_class(test_file):
    name = test_file[:-5]
    for root in ("src/test/java/", "src/main/java/"):
        if name.startswith(root):
            name = name[len(root):]
    return name.replace("/", ".")


def run(stack_id, project_dir, test_files):
    stack = stack_of(stack_id)
    limits = stack["limits"]
    report = {"compiled": False, "compileErrors": [], "tests": [], "outcome": "finished", "compileMs": 0, "runMs": 0}
    found = runtime(stack["language"])
    if not found or not meets(found[2], stack["runtime"]):
        return report | {"outcome": "unavailable", "message": f"needs {stack['language']} {stack['runtime']} or later"}
    program, compiler, _ = found
    store = packages(stack)
    work = Path(tempfile.mkdtemp(prefix="opengrind-apps-")).resolve()
    try:
        shutil.copytree(project_dir, work, dirs_exist_ok=True)
        own = work / ".opengrind"
        own.mkdir()
        files = project_files(work)
        result = own / "report.json"
        memory = limits["memoryMB"]
        if stack["language"] == "java":
            jars = [str(p) for p in sorted((store / "jars").iterdir())]
            classes = own / "classes"
            sources = [f for f in files if f.endswith(".java") and (f.startswith("src/main/java/") or f.startswith("src/test/java/"))]
            (own / "javac.args").write_text("\n".join(["-cp", argfile_line(os.pathsep.join(jars)), *map(argfile_line, sources)]) + "\n")
            code, ms = launch([compiler, "-encoding", "UTF-8", "-parameters", "-proc:none", "-g", "-nowarn", "--release", stack["runtime"],
                               "-d", str(classes), "@.opengrind/javac.args"], work, limits["compileMs"], True, {}, own / "compile.log")
            report["compileMs"] = round(ms)
            if code is None:
                return report | {"outcome": "timedOut", "message": "compiling took too long"}
            if code != 0:
                log = (own / "compile.log").read_text(errors="replace")
                return report | {"compileErrors": java_compile_errors(log) or [{"file": "", "line": 0, "message": log[-4000:]}]}
            for resources in ("src/main/resources", "src/test/resources"):
                if (work / resources).is_dir():
                    shutil.copytree(work / resources, classes, dirs_exist_ok=True)
            report["compiled"] = True
            classpath = os.pathsep.join([str(classes), *jars])
            (own / "java.args").write_text("\n".join(["-cp", argfile_line(classpath)]) + "\n")
            agent = [f"-javaagent:{j}" for j in jars if re.search(r"/mockito-core-[\d.]+\.jar$", j)]
            command = [program, f"-Xmx{memory - 512}m", "-XX:+UseSerialGC", "-XX:TieredStopAtLevel=1", "-XX:-UsePerfData", "-Xshare:auto",
                       "-XX:+ExitOnOutOfMemoryError", "-Djava.awt.headless=true", "-Dfile.encoding=UTF-8", "-Dstdout.encoding=UTF-8", "-Dstderr.encoding=UTF-8", "-Duser.timezone=UTC",
                       "-Duser.language=en", "-Duser.country=US", f"-Djava.io.tmpdir={work}", "-Dnet.bytebuddy.experimental=true", "-Dspring.main.banner-mode=off",
                       "-Dspring.main.log-startup-info=false", "-Dlogging.level.root=WARN", *[f"-Dlogging.level.{p}=INFO" for p in java_packages(files)],
                       *agent, "@.opengrind/java.args", "org.junit.platform.console.ConsoleLauncher", "execute",
                       "--disable-banner", "--disable-ansi-colors", "--details=none", "--reports-dir", str(own / "reports"),
                       "--config=junit.platform.output.capture.stdout=true", "--config=junit.platform.output.capture.stderr=true",
                       *[a for t in test_files for a in ("--select-class", java_class(t))]]
            code, ms = launch(command, work, limits["runMs"], False, {}, own / "run.log")
            report["runMs"] = round(ms)
            report["tests"] = junit_tests(own / "reports", files) if (own / "reports").is_dir() else []
        elif stack["language"] == "python":
            labels = [t[:-3].replace("/", ".") for t in test_files]
            shutil.copyfile(HARNESS / "django_runner.py", own / "django_runner.py")
            command = [program, "-I", "-B", "-X", "utf8", str(own / "django_runner.py"), str(result), str(store / "site"), *labels]
            code, ms = launch(command, work, limits["runMs"], False, {"PYTHONDONTWRITEBYTECODE": "1", "PYTHONIOENCODING": "utf-8", "TZ": "UTC"}, own / "run.log")
            report["runMs"] = round(ms)
        else:
            (work / "node_modules").symlink_to(store / "node_modules")
            for name in ("node_runner.mjs", "node_reporter.mjs"):
                shutil.copyfile(HARNESS / name, own / name)
            command = [program, f"--max-old-space-size={memory - 256}", f"--test-reporter={(own / 'node_reporter.mjs').as_uri()}",
                       "--test-reporter-destination=stdout", str(own / "node_runner.mjs"), str(result), *test_files]
            code, ms = launch(command, work, limits["runMs"], False, {"TZ": "UTC"}, own / "run.log")
            report["runMs"] = round(ms)
        if stack["language"] != "java" and result.exists():
            report |= json.loads(result.read_text())
            for test in report["tests"]:
                if "output" in test and not (text := output(test["output"], stack["language"], TEST_OUTPUT)):
                    del test["output"]
                elif "output" in test:
                    test["output"] = text
        if (whole := output((own / "run.log").read_text(errors="replace"), stack["language"], RUN_OUTPUT)):
            report["output"] = whole
        if code is None:
            report["outcome"] = "timedOut"
        elif not report["tests"] and report["compiled"] is not False and not report["compileErrors"]:
            report["outcome"] = "crashed"
            report["message"] = (own / "run.log").read_text(errors="replace")[-4000:]
        if stack["language"] != "java" and not result.exists() and code is not None:
            report["outcome"] = "crashed"
            report["message"] = (own / "run.log").read_text(errors="replace")[-4000:]
        return report
    finally:
        if not os.environ.get("OPENGRIND_KEEP"):
            shutil.rmtree(work, ignore_errors=True)
        else:
            print(f"kept {work}", file=sys.stderr)


if __name__ == "__main__":
    if len(sys.argv) < 4:
        sys.exit(__doc__)
    print(json.dumps(run(sys.argv[1], Path(sys.argv[2]), sys.argv[3:]), indent=1))
