"""Runs an Apps question's Django tests in this process and writes one report.

    python3 -I -B django_runner.py REPORT SITE LABEL...

The working directory is the project; this file is copied into its .opengrind folder, beside the run's own files. SITE is the folder the stack's wheels are unpacked into. Each LABEL is a test module
(`books.tests.test_api`). The project's settings are used as they are, except the database, which is SQLite in memory, and, when
the settings name none, the password hasher, which is a fast one. Tests run one after another in this process: the run's sandbox
starts no process. The report's shape is the app's AppReport (compiled, compileErrors, tests). What a test prints or logs is kept
with it (its `output`) and still goes to this process's own output, which is the run's whole output.
"""

import importlib
import io
import json
import logging
import os
import re
import sys
import time
import traceback
import unittest

REPORT, SITE, LABELS = sys.argv[1], sys.argv[2], sys.argv[3:]
PROJECT = os.getcwd()
MESSAGE_LIMIT = 4000
OUTPUT_LIMIT = 64 * 1024  # the most of one test's output kept here; the app cuts it shorter


def relative(path):
    """A project file's path relative to the project, or None for a file outside it."""
    full = os.path.realpath(path)
    root = os.path.realpath(PROJECT) + os.sep
    if not full.startswith(root):
        return None
    name = full[len(root):].replace(os.sep, "/")
    return None if name.startswith(".opengrind/") else name


def where(tb):
    """The innermost frame of a traceback that is in the project: (file, line)."""
    found = (None, None)
    for frame, line in traceback.walk_tb(tb):
        name = relative(frame.f_code.co_filename)
        if name is not None:
            found = (name, line)
    return found


def message_of(error_type, value):
    text = "".join(traceback.format_exception_only(error_type, value)).strip()
    return text[:MESSAGE_LIMIT]


def compile_error(error):
    """A module that didn't import: where, and why."""
    if isinstance(error, SyntaxError) and error.filename:
        return {"file": relative(error.filename) or os.path.basename(error.filename), "line": error.lineno or 0,
                "message": f"{type(error).__name__}: {error.msg}"}
    file, line = where(error.__traceback__)
    return {"file": file or "", "line": line or 0, "message": message_of(type(error), error)}


def settings_module():
    if os.environ.get("DJANGO_SETTINGS_MODULE"):
        return os.environ["DJANGO_SETTINGS_MODULE"]
    manage = os.path.join(PROJECT, "manage.py")
    if os.path.exists(manage):
        with open(manage, encoding="utf-8") as f:
            found = re.search(r"DJANGO_SETTINGS_MODULE['\"]\s*,\s*['\"]([\w.]+)['\"]", f.read())
        if found:
            return found.group(1)
    for folder, _, files in sorted(os.walk(PROJECT)):
        if "settings.py" in files:
            return relative(os.path.join(folder, "settings")).replace("/", ".")
    return None


def write(report):
    with open(REPORT, "w", encoding="utf-8") as f:
        json.dump(report, f)


class Tee(io.TextIOBase):
    """A stream that writes through to `stream` and, while a test runs, keeps what is written for it."""

    def __init__(self, stream, capture):
        self.stream = stream
        self.capture = capture

    def writable(self):
        return True

    @property
    def encoding(self):
        return self.stream.encoding

    def __getattr__(self, name):
        # Everything else a stream has (buffer, errors, fileno, isatty…) is the wrapped stream's.
        return getattr(self.stream, name)

    def write(self, text):
        self.capture.keep(text)
        return self.stream.write(text)

    def flush(self):
        self.stream.flush()


class Capture:
    """One test's stdout and stderr, logging's handlers on them included, in the order written, up to OUTPUT_LIMIT characters."""

    def __init__(self):
        self.kept = None
        self.size = 0
        self.moved = []

    def keep(self, text):
        if self.kept is not None and self.size < OUTPUT_LIMIT:
            part = str(text)[: OUTPUT_LIMIT - self.size]
            self.kept.append(part)
            self.size += len(part)

    def start(self):
        self.kept, self.size = [], 0
        out, err = sys.stdout, sys.stderr
        sys.stdout, sys.stderr = Tee(out, self), Tee(err, self)
        # A logging handler holds the stream it was given when it was made; one on stdout or stderr writes here while the test runs.
        loggers = [logging.root] + [lg for lg in logging.root.manager.loggerDict.values() if isinstance(lg, logging.Logger)]
        for handler in {h for lg in loggers for h in lg.handlers}:
            if isinstance(handler, logging.StreamHandler) and handler.stream in (out, err):
                self.moved.append((handler, handler.stream))
                handler.setStream(sys.stdout if handler.stream is out else sys.stderr)

    def stop(self):
        if isinstance(sys.stdout, Tee):
            sys.stdout = sys.stdout.stream
        if isinstance(sys.stderr, Tee):
            sys.stderr = sys.stderr.stream
        for handler, stream in self.moved:
            handler.setStream(stream)
        self.moved = []
        text = "".join(self.kept or [])
        self.kept = None
        return text


class Recorder(unittest.TextTestResult):
    """Notes each test's outcome, time, message, place and output."""

    records = []
    capture = None

    def startTest(self, test):
        self._started = time.perf_counter()
        super().startTest(test)
        Recorder.capture = Recorder.capture or Capture()
        Recorder.capture.start()

    def stopTest(self, test):
        output = Recorder.capture.stop() if Recorder.capture else ""
        super().stopTest(test)
        if output:
            test_id = self._id(test)
            for record in Recorder.records:
                if record["id"] == test_id:
                    record["output"] = (record.get("output", "") + output)[:OUTPUT_LIMIT]

    @staticmethod
    def _id(test):
        parts = test.id().split(".")
        return ".".join(parts[-2:]) if len(parts) >= 2 else test.id()

    def _note(self, test, passed, err=None, message=None):
        ms = (time.perf_counter() - getattr(self, "_started", time.perf_counter())) * 1000
        record = {"id": self._id(test), "passed": passed, "ms": round(ms, 3)}
        if err is not None:
            error_type, value, tb = err
            record["message"] = message_of(error_type, value)
            file, line = where(tb)
            if file:
                record["file"], record["line"] = file, line
        elif message:
            record["message"] = message
        for earlier in Recorder.records:
            if earlier["id"] == record["id"]:
                # A failed subtest already failed it; the test's own end doesn't pass it again.
                if earlier["passed"] and not passed:
                    earlier.update(record)
                return
        Recorder.records.append(record)

    def addSuccess(self, test):
        super().addSuccess(test)
        self._note(test, True)

    def addFailure(self, test, err):
        super().addFailure(test, err)
        self._note(test, False, err)

    def addError(self, test, err):
        super().addError(test, err)
        # A class's or module's setup that failed is reported against the "test" unittest makes for it.
        self._note(test, False, err)

    def addSkip(self, test, reason):
        super().addSkip(test, reason)
        self._note(test, True, message=f"Skipped: {reason}")

    def addExpectedFailure(self, test, err):
        super().addExpectedFailure(test, err)
        self._note(test, True)

    def addUnexpectedSuccess(self, test):
        super().addUnexpectedSuccess(test)
        self._note(test, False, message="It passed, but was expected to fail.")

    def addSubTest(self, test, subtest, err):
        super().addSubTest(test, subtest, err)
        if err is not None:
            self._note(test, False, err)


def main():
    # Line by line, so what is printed and what is logged (stderr) stay in the order they were written.
    sys.stdout.reconfigure(line_buffering=True)
    sys.path[:] = [PROJECT] + [p for p in sys.path if p and os.path.realpath(p) != os.path.dirname(os.path.realpath(__file__))] + [SITE]
    module = settings_module()
    if not module:
        write({"compiled": False, "compileErrors": [{"file": "", "line": 0, "message": "No settings.py in the project."}], "tests": []})
        return
    os.environ["DJANGO_SETTINGS_MODULE"] = module
    try:
        import django
        from django.conf import settings
        settings.DATABASES = {"default": {"ENGINE": "django.db.backends.sqlite3", "NAME": ":memory:"}}
        if not settings.is_overridden("PASSWORD_HASHERS"):
            settings.PASSWORD_HASHERS = ["django.contrib.auth.hashers.MD5PasswordHasher"]
        django.setup()
    except Exception as error:  # the settings, an app or a model didn't import
        write({"compiled": False, "compileErrors": [compile_error(error)], "tests": []})
        return

    errors = []
    for label in LABELS:
        try:
            importlib.import_module(label)
        except Exception as error:
            errors.append(compile_error(error))
    if errors:
        write({"compiled": False, "compileErrors": errors, "tests": []})
        return

    from django.test.runner import DiscoverRunner

    class Runner(DiscoverRunner):
        def get_resultclass(self):
            return Recorder

        def get_test_runner_kwargs(self):
            # unittest's own summary (each failure again, "Ran 3 tests") is not the app's output: the report says it.
            return {**super().get_test_runner_kwargs(), "stream": io.StringIO()}

    runner = Runner(verbosity=0, interactive=False, parallel=1)
    try:
        runner.run_tests(LABELS)
    except Exception as error:  # a system check, or the test database that couldn't be made
        write({"compiled": False, "compileErrors": [compile_error(error)], "tests": Recorder.records})
        return
    write({"compiled": True, "compileErrors": [], "tests": Recorder.records})


if __name__ == "__main__":
    main()
