"""Rebuilds the package list of a framework in formats/stacks.json.

    python3 jobs/apps/lock.py spring-boot      # or django, express, all
    python3 jobs/apps/lock.py spring-boot --from <lock.json>   # take an app's own jar lock (its "jars" list) as the stack's

Each stack's packages are the newest release of a fixed line (LINES below), with every package it needs, as the app downloads
them: name, version, file, size, SHA-256 and the file's address on the package's public registry. A version bump is a change of
LINES and one run. Needs the network; spring-boot needs Gradle (Homebrew's `gradle`), express needs npm. After a run: run
jobs/verify/formats.py, then jobs/local/local.sh sync for the Mac's copy.
"""
import hashlib, json, re, shutil, subprocess, sys, tempfile, urllib.request
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
STACKS = ROOT / "formats" / "stacks.json"
MAVEN = "https://repo1.maven.org/maven2"

# The release lines. The newest patch of each is taken.
LINES = {
    "spring-boot": {"boot": "3.4"},
    "django": {"django": "5.2", "also": ["asgiref", "sqlparse", "tzdata"]},
    "express": {"express": "5", "also": ["light-my-request"]},
}

SPRING_STARTERS = [
    "org.springframework.boot:spring-boot-starter-web",
    "org.springframework.boot:spring-boot-starter-security",
    "org.springframework.boot:spring-boot-starter-data-jpa",
    "org.springframework.boot:spring-boot-starter-validation",
    "com.h2database:h2",
    "org.springframework.boot:spring-boot-starter-test",
    "org.springframework.security:spring-security-test",
    # The console launcher that runs the tests without a build tool, at the JUnit version Spring Boot's BOM picks.
    "org.junit.platform:junit-platform-console",
]


def get(url):
    request = urllib.request.Request(url, headers={"User-Agent": "opengrind-lock"})
    with urllib.request.urlopen(request, timeout=120) as response:
        return response.read()


def get_json(url):
    return json.loads(get(url))


def numbers(version):
    return [int(n) for n in re.findall(r"\d+", version)]


def newest(versions, line):
    plain = [v for v in versions if re.fullmatch(r"[\d.]+", v) and (v == line or v.startswith(line + "."))]
    if not plain:
        sys.exit(f"no release of line {line}")
    return max(plain, key=numbers)


def measured(url):
    data = get(url)
    return len(data), hashlib.sha256(data).hexdigest()


# Spring Boot: Gradle resolves the test classpath from Spring Boot's own BOM.

GRADLE = """
plugins {{ id 'java' }}
repositories {{ mavenCentral() }}
dependencies {{
    implementation platform('org.springframework.boot:spring-boot-dependencies:{boot}')
{deps}
}}
tasks.register('lock') {{
    def artifacts = configurations.testRuntimeClasspath.incoming.artifacts
    doLast {{
        artifacts.artifacts.each {{ a ->
            def id = a.id.componentIdentifier
            println "LOCK ${{id.group}}:${{id.module}}:${{id.version}}:${{a.file.name}}"
        }}
    }}
}}
"""


def spring_boot():
    meta = get(f"{MAVEN}/org/springframework/boot/spring-boot/maven-metadata.xml").decode()
    boot = newest(re.findall(r"<version>([^<]+)</version>", meta), LINES["spring-boot"]["boot"])
    gradle = shutil.which("gradle") or sys.exit("spring-boot needs gradle (brew install gradle)")
    with tempfile.TemporaryDirectory() as work:
        deps = "\n".join(f"    testImplementation '{d}'" for d in SPRING_STARTERS)
        Path(work, "build.gradle").write_text(GRADLE.format(boot=boot, deps=deps))
        Path(work, "settings.gradle").write_text("rootProject.name = 'lock'\n")
        out = subprocess.run([gradle, "-q", "--no-configuration-cache", "--no-daemon", "lock"], cwd=work, capture_output=True, text=True)
        if out.returncode:
            sys.exit(out.stdout + out.stderr)
    packages = []
    for line in sorted(set(l[5:] for l in out.stdout.splitlines() if l.startswith("LOCK "))):
        group, module, version, file = line.split(":", 3)
        url = f"{MAVEN}/{group.replace('.', '/')}/{module}/{version}/{file}"
        size, sha = measured(url)
        packages.append({"name": f"{group}:{module}", "version": version, "file": file, "size": size, "sha256": sha, "upstream": url})
    return {"version": boot}, packages


# Django: wheels from PyPI, pure Python only, with what each requires (markers ignored, so one list serves every system).

def wheel_of(name, version):
    info = get_json(f"https://pypi.org/pypi/{name}/{version}/json")
    wheels = [f for f in info["urls"] if f["packagetype"] == "bdist_wheel" and re.search(r"-(py3|py2\.py3)-none-any\.whl$", f["filename"])]
    if not wheels:
        sys.exit(f"{name} {version} has no pure-Python wheel")
    return info, wheels[0]


def requirement_names(info):
    names = []
    for requirement in info["info"].get("requires_dist") or []:
        if "extra ==" in requirement:
            continue
        names.append(re.match(r"[A-Za-z0-9._-]+", requirement).group(0).lower().replace("_", "-"))
    return names


def django():
    line = LINES["django"]
    todo = [("django", newest(get_json("https://pypi.org/pypi/django/json")["releases"], line["django"]))]
    todo += [(name, None) for name in line["also"]]
    seen, packages = {}, []
    while todo:
        name, version = todo.pop(0)
        if name in seen:
            continue
        version = version or get_json(f"https://pypi.org/pypi/{name}/json")["info"]["version"]
        info, wheel = wheel_of(name, version)
        seen[name] = version
        packages.append({"name": info["info"]["name"], "version": version, "file": wheel["filename"], "size": wheel["size"],
                         "sha256": wheel["digests"]["sha256"], "upstream": wheel["url"]})
        todo += [(n, None) for n in requirement_names(info) if n not in seen]
    return {"version": seen["django"]}, sorted(packages, key=lambda p: p["name"].lower())


# Express: npm resolves the tree (a lock file only, nothing installed); each tarball is measured here.

def express():
    npm = shutil.which("npm") or sys.exit("express needs npm")
    line = LINES["express"]
    with tempfile.TemporaryDirectory() as work:
        Path(work, "package.json").write_text(json.dumps({"name": "lock", "private": True}))
        wanted = [f"express@{line['express']}"] + line["also"]
        out = subprocess.run([npm, "install", "--package-lock-only", "--ignore-scripts", "--no-audit", "--no-fund", *wanted],
                             cwd=work, capture_output=True, text=True)
        if out.returncode:
            sys.exit(out.stdout + out.stderr)
        lock = json.loads(Path(work, "package-lock.json").read_text())
    packages = []
    for path, entry in sorted(lock["packages"].items()):
        if not path:
            continue
        if entry.get("dev") or entry.get("optional"):
            continue
        name = path.rsplit("node_modules/", 1)[1]
        url = entry["resolved"]
        size, sha = measured(url)
        packages.append({"name": name, "version": entry["version"], "file": url.rsplit("/", 1)[1], "size": size, "sha256": sha,
                         "upstream": url, "path": path})
    express_version = next(p["version"] for p in packages if p["path"] == "node_modules/express")
    return {"version": express_version}, packages


RESOLVERS = {"spring-boot": spring_boot, "django": django, "express": express}


def from_lock(path):
    """An app's own lock file (`{"springBoot": ..., "jars": [{group, artifact, version, file, size, sha256, url}]}`): the jars it
    was proven with, each measured again here."""
    lock = json.loads(Path(path).read_text())
    packages = []
    for jar in lock["jars"]:
        url = f"{MAVEN}/{jar['group'].replace('.', '/')}/{jar['artifact']}/{jar['version']}/{jar['file']}"
        size, sha = measured(url)
        if (size, sha) != (jar["size"], jar["sha256"]):
            sys.exit(f"{jar['file']}: Maven Central's copy differs from the lock's")
        packages.append({"name": f"{jar['group']}:{jar['artifact']}", "version": jar["version"], "file": jar["file"], "size": size,
                         "sha256": sha, "upstream": url})
    return {"version": lock["springBoot"]}, packages


def main():
    wanted = sys.argv[1:] or ["all"]
    if len(wanted) == 3 and wanted[1] == "--from":
        source = wanted[2]
        RESOLVERS[wanted[0]] = lambda: from_lock(source)
        wanted = wanted[:1]
    ids = list(RESOLVERS) if wanted == ["all"] else wanted
    stacks = json.loads(STACKS.read_text())
    for stack_id in ids:
        entry = next((s for s in stacks["stacks"] if s["id"] == stack_id), None)
        if entry is None:
            sys.exit(f"formats/stacks.json has no stack {stack_id}")
        framework, packages = RESOLVERS[stack_id]()
        entry["version"] = framework["version"]
        entry["packages"] = packages
        total = sum(p["size"] for p in packages)
        print(f"{stack_id} {framework['version']}: {len(packages)} packages, {total / 1e6:.1f} MB")
    STACKS.write_text(json.dumps(stacks, indent=1, ensure_ascii=False) + "\n")


if __name__ == "__main__":
    main()
