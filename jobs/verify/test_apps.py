"""The app task check and build (apps.py) on the small app and task in fixtures/apps, and on broken copies of them.

The run checks are tried with a stand-in for the framework runner that reads the Django project instead of running it.
OPENGRIND_RECORD_APP_PAGE=1 rewrites shared/fixtures/dossier/codebase-app-page.json, the page both apps' tests decode.
"""
import difflib, json, os, shutil, sys, tempfile, unittest
from pathlib import Path

import jsonschema, yaml

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import apps  # noqa: E402
import codebase  # noqa: E402

ROOT = HERE.parents[1]
FIXTURE = HERE / "fixtures/apps/catalog"
PAGE_FIXTURE = ROOT / "shared/fixtures/dossier/codebase-app-page.json"
SCHEMAS, REGISTRY = codebase.load_schemas()
TAXONOMY = yaml.safe_load((ROOT / "catalog/taxonomy.yaml").read_text())
# Markdown lives only where the docs rule allows it, so the fixture's README and brief are written here.
README = ("# Team notes\n\nThe service keeps a team's notes.\n\n- `POST /api/notes` with `{\"title\": ...}` creates a note: 201, or 400 when the title is empty.\n"
          "- `GET /api/notes` lists the notes, newest first.\n- `POST /api/notes/{id}/archive` archives a note and answers with it, or 404.\n")
STATEMENT = "You have joined the team that owns a small notes service. Two issues are open, and the team wants notes archived.\n"


class Fixture(unittest.TestCase):
    def setUp(self):
        self.tmp = Path(tempfile.mkdtemp(prefix="opengrind-apps-"))
        self.cat = self.tmp / "catalog"
        shutil.copytree(FIXTURE, self.cat)
        for stack in apps.STACKS:
            (self.cat / "apps/notes" / stack / "README.md").write_text(README)
        self.dir = self.cat / "questions/codebase/notes-order"
        (self.dir / "statement.md").write_text(STATEMENT)

    def tearDown(self):
        shutil.rmtree(self.tmp, ignore_errors=True)

    def edit(self, path, change):
        if path.suffix == ".yaml":
            tree = yaml.safe_load(path.read_text())
            change(tree)
            path.write_text(yaml.safe_dump(tree, sort_keys=False))
        else:
            path.write_text(change(path.read_text()))

    def static(self):
        t = apps.Task(self.dir)
        return t, apps.static_problems(t, SCHEMAS, REGISTRY, TAXONOMY)

    def fails_with(self, words):
        _, fails = self.static()
        self.assertTrue(any(words in f for f in fails), fails)


class Passes(Fixture):
    def test_the_fixture_app_and_task_pass(self):
        self.assertEqual(apps.app_problems(self.cat / "apps/notes", SCHEMAS, REGISTRY), [])
        said = []
        self.assertEqual(apps.check(self.dir, SCHEMAS, REGISTRY, TAXONOMY, apps_run=False, say=said.append), [])
        self.assertTrue(said and "skipped" in said[0], "with the run checks off they say they are skipped")

    def test_the_frameworks_name_their_tests_alike(self):
        t, fails = self.static()
        self.assertEqual(fails, [])
        self.assertEqual(set(t.tests["spring-boot"]), set(t.tests["express"]))
        self.assertEqual(t.tests["django"]["rejects-a-blank-title"], ("hidden", "notes/test_hidden.py"))

    def test_a_test_id_is_the_name_in_kebab_case(self):
        for name in ("createsANote", "test_creates_a_note", "creates a note", "creates-a-note"):
            self.assertEqual(apps.test_id(name), "creates-a-note")
        self.assertEqual(apps.test_id("rejects401WhenNoToken"), apps.test_id("test_rejects_401_when_no_token"))
        self.assertEqual(apps.test_id("readsHTTPHeaders"), "reads-http-headers")

    def test_app_tasks_are_left_out_of_the_project_check(self):
        self.assertEqual(codebase.question_dirs(self.cat), [])
        self.assertEqual(codebase.question_dirs(self.cat, apps=True), [self.dir])


class Breaks(Fixture):
    def test_a_start_patch_that_does_not_apply(self):
        self.edit(self.dir / "start/django.patch", lambda t: t.replace('key=lambda n: n["createdAt"], reverse=True)', 'key=lambda n: n["id"], reverse=True)'))
        self.fails_with("start/django.patch: patch -p1 refuses it")

    def test_a_fix_that_does_not_apply_to_the_start(self):
        self.edit(self.dir / "fixes/N1/express.patch", lambda t: t.replace("a.createdAt - b.createdAt", "a.id - b.id"))
        self.fails_with("fixes/N1/express.patch")

    def test_frameworks_with_different_tests(self):
        self.edit(self.dir / "tests/express/hidden/test/hidden.test.js", lambda t: t.replace("keeps the title trimmed", "keeps titles trimmed"))
        self.fails_with("tests/express and tests/spring-boot have different tests")

    def test_a_bug_naming_a_test_no_file_has(self):
        self.edit(self.dir / "codebase.yaml", lambda b: b["bugs"][0]["tests"].append("lists-notes-by-title"))
        self.fails_with("no test file has the test lists-notes-by-title")

    def test_a_test_in_no_phase(self):
        self.edit(self.dir / "codebase.yaml", lambda b: b["phases"][0]["tests"].remove("keeps-the-title-trimmed"))
        self.fails_with("tests in no phase: ['keeps-the-title-trimmed']")

    def test_a_held_back_word_in_the_brief(self):
        self.edit(self.dir / "codebase.yaml", lambda b: b["phases"][0].update(brief="The sort order of the list is off, users say."))
        self.fails_with("neverReveal 'sort order' is in phase fix brief")

    def test_a_held_back_word_in_a_comment_of_the_start(self):
        self.edit(self.cat / "apps/notes/django/notes/service.py", lambda t: t.replace("    def create(self, title):", "    # validation happens here\n    def create(self, title):"))
        _, fails = self.static()
        self.assertTrue(any("start/django.patch" in f for f in fails) or any("neverReveal 'validation'" in f for f in fails), fails)

    def test_a_web_address_in_code_but_not_a_dotted_name(self):
        self.assertEqual(apps.code_problems("x.js", "logger.info(req.app.locals); import org.springframework.boot;"), [])
        self.assertTrue(apps.code_problems("x.js", "// see https://example.test/docs"))
        self.edit(self.cat / "apps/notes/express/README.md", lambda t: t + "\nMore at www.example.com.\n")
        self.assertTrue(any("express/README.md" in f for f in apps.app_problems(self.cat / "apps/notes", SCHEMAS, REGISTRY)))

    def test_an_app_task_with_a_thin_class(self):
        self.edit(self.dir / "codebase.yaml", lambda b: b.update(signature={"kind": "class", "name": "Notes", "constructor": [], "methods": []}))
        _, fails = self.static()
        self.assertTrue(fails)

    def test_an_app_task_without_its_frameworks(self):
        self.edit(self.dir / "question.yaml", lambda q: q.pop("stacks"))
        self.fails_with("question.yaml")

    def test_a_framework_the_app_lacks(self):
        shutil.rmtree(self.cat / "apps/notes/express")
        self.assertTrue(any("express/ is missing" in f for f in apps.app_problems(self.cat / "apps/notes", SCHEMAS, REGISTRY)))

    def test_the_app_rules(self):
        files = {"README.md": "x", **{f"src/f{i}.js": "" for i in range(149)}}
        self.assertIsNone(apps.project_problem("javascript", files))
        self.assertIn("at most 150 files", apps.project_problem("javascript", {**files, "src/g.js": ""}))
        deep = "/".join(["a"] * 11) + "/X.java"
        self.assertIsNone(apps.project_problem("java", {"README.md": "x", deep: "package a;"}))
        self.assertIn("more than 12 levels", apps.project_problem("java", {"README.md": "x", "b/" + deep: ""}))
        self.assertIsNone(apps.project_problem("python", {"README.md": "x", "clinic/migrations/0001_initial.py": ""}))
        self.assertIn("not a python file", apps.project_problem("python", {"README.md": "x", "run.sh": ""}))
        self.assertIn("README.md is missing", apps.project_problem("python", {"manage.py": ""}))


class FakeRunner:
    """Stands in for apps_run: reads a Django project's service and views and says which tests would pass."""

    def __init__(self):
        self.runs = 0

    def run(self, stack, project_dir, test_files):
        self.runs += 1
        service = (Path(project_dir) / "notes/service.py").read_text()
        views = (Path(project_dir) / "notes/views.py").read_text()
        newest = "reverse=True" in service
        checked = "not title.strip()" in service
        archives = "def archive" in service and "def archive" in views
        passed = {"creates-a-note": True, "lists-notes-newest-first": newest, "rejects-an-empty-title": checked, "rejects-a-blank-title": checked,
                  "keeps-the-title-trimmed": True, "archives-a-note": archives, "archiving-an-unknown-note-is-not-found": archives}
        names = {"test_" + k.replace("-", "_"): v for k, v in passed.items()}
        return [{"test": name, "passed": ok, "file": "notes/test_task.py", "line": 1} for name, ok in names.items()]


class Runs(Fixture):
    def ready(self):
        t, fails = self.static()
        self.assertEqual(fails, [])
        return t

    def test_the_run_checks_pass_on_the_fixture(self):
        runner = FakeRunner()
        self.assertEqual(apps.run_problems(self.ready(), runner, stacks=["django"]), [])
        self.assertEqual(runner.runs, 5)   # the reference, the start, each fix, and every fix together

    def test_a_fix_that_also_fixes_another_bug(self):
        t = self.ready()
        t.fixed[("N1", "django")] = apps.cb.apply_patch(t.fixed[("N1", "django")], (self.dir / "fixes/N2/django.patch").read_text())
        fails = apps.run_problems(t, FakeRunner(), stacks=["django"])
        self.assertTrue(any("fixing N1" in f for f in fails), fails)

    def test_a_start_that_misses_a_bug(self):
        t = self.ready()
        t.started["django"] = apps.cb.apply_patch(t.started["django"], (self.dir / "fixes/N2/django.patch").read_text())
        fails = apps.run_problems(t, FakeRunner(), stacks=["django"])
        self.assertTrue(any("the start fails" in f and "check 1" in f for f in fails), fails)

    def test_a_test_leaning_on_a_decoy(self):
        decoy = self.cat / "apps/notes/decoys/unbounded-list"
        decoy.mkdir(parents=True)
        path = "notes/service.py"
        before = (self.cat / "apps/notes/django" / path).read_text()
        after = before.replace(', reverse=True)', ')')
        diff = difflib.unified_diff(before.splitlines(True), after.splitlines(True), f"a/{path}", f"b/{path}")
        (decoy / "django.patch").write_text("".join(diff))
        fails = apps.run_problems(self.ready(), FakeRunner(), stacks=["django"])
        self.assertTrue(any("decoy unbounded-list" in f for f in fails), fails)


class Page(Fixture):
    def built(self):
        full, listing = apps.page(self.dir)
        return full, listing

    def test_the_page_carries_each_framework_s_start_with_its_tests_read_only(self):
        full, listing = self.built()
        start = full["codebase"]["start"]
        self.assertEqual(list(start), ["spring-boot", "django", "express"])
        self.assertEqual(start["django"]["language"], "python")
        self.assertEqual(start["django"]["readOnly"], ["notes/test_task.py"])
        self.assertIn("notes/test_task.py", start["django"]["files"])
        self.assertNotIn("notes/test_hidden.py", start["django"]["files"])
        self.assertNotIn("reverse=True", start["django"]["files"]["notes/service.py"])          # the bug is in the start
        self.assertIn("reverse=True", full["heldBack"]["reference"]["files"]["django"]["notes/service.py"])
        self.assertEqual(full["tests"]["hidden"]["files"]["express"], {"test/hidden.test.js": (self.dir / "tests/express/hidden/test/hidden.test.js").read_text()})
        self.assertEqual([p["tests"] for p in full["codebase"]["phases"]],
                         [["creates-a-note", "lists-notes-newest-first", "rejects-an-empty-title"], ["archives-a-note"]])
        self.assertEqual(listing["stacks"], ["spring-boot", "django", "express"])
        self.assertNotIn("task", full)

    def test_the_page_as_served_fits_the_format(self):
        full, _ = self.built()
        page = {k: v for k, v in full.items() if k != "heldBack"}
        page["tests"] = {k: v for k, v in page["tests"].items() if k != "hidden"}
        validator = jsonschema.Draft202012Validator(json.loads((ROOT / "formats/page.schema.json").read_text()))
        self.assertEqual([e.message for e in validator.iter_errors(page)], [])

    def test_the_shared_page_fixture_is_what_the_build_makes(self):
        full, _ = self.built()
        text = json.dumps(full, indent=1, ensure_ascii=False, sort_keys=True) + "\n"
        if os.environ.get("OPENGRIND_RECORD_APP_PAGE"):
            PAGE_FIXTURE.parent.mkdir(parents=True, exist_ok=True)
            PAGE_FIXTURE.write_text(text)
        self.assertEqual(PAGE_FIXTURE.read_text(), text, "OPENGRIND_RECORD_APP_PAGE=1 rewrites it; then record the apps' decoding too")


if __name__ == "__main__":
    unittest.main()
