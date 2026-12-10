"""Unit tests for jobs/local/ci_plan.py."""
import importlib.util
import unittest
from pathlib import Path
from unittest import mock

SPEC = importlib.util.spec_from_file_location("ci_plan", Path(__file__).with_name("ci_plan.py"))
ci_plan = importlib.util.module_from_spec(SPEC)
assert SPEC.loader is not None
SPEC.loader.exec_module(ci_plan)


class CiPlanTests(unittest.TestCase):
    def _plan_for_files(self, files, dsa_output=""):
        fake_proc = mock.Mock(stdout=dsa_output)
        with (
            mock.patch.object(ci_plan, "git", return_value="\n".join(files)),
            mock.patch.object(ci_plan.subprocess, "run", return_value=fake_proc),
        ):
            return ci_plan.plan("deadbeef")

    def test_plan_all_enables_linux(self):
        result = ci_plan.plan("all")
        self.assertTrue(result["mac"])
        self.assertTrue(result["windows"])
        self.assertTrue(result["linux"])

    def test_linux_only_change_enables_linux_only(self):
        result = self._plan_for_files(["linux/OpenGrind.App/Shell/Shell.cs"])
        self.assertTrue(result["linux"])
        self.assertFalse(result["windows"])
        self.assertFalse(result["mac"])

    def test_shared_runner_and_speech_changes_enable_linux_and_windows(self):
        for path in [
            "windows/OpenGrind.Runner/Platform/LinuxSandbox.cs",
            "windows/OpenGrind.Speech/Platform/PipeWirePulseBackend.cs",
            "windows/OpenGrind.Data/Database/AppStore.cs",
            "windows/OpenGrind.App/App/AppModel.Navigation.cs",
            "shared/look/themes.json",
            "formats/catalog.sql",
            "mac/Sources/OpenGrindCore/Resources/Prompts/system.md",
            ".github/workflows/ci.yml",
        ]:
            with self.subTest(path=path):
                result = self._plan_for_files([path])
                self.assertTrue(result["linux"], f"expected linux=True for {path}")

    def test_docs_only_change_disables_app_suites(self):
        result = self._plan_for_files(["docs/two-apps.md"])
        self.assertFalse(result["linux"])
        self.assertFalse(result["windows"])
        self.assertFalse(result["mac"])


if __name__ == "__main__":
    unittest.main()
