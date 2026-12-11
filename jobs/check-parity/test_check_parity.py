"""Tests for the parity check. Run: python3 -m unittest discover -s jobs/check-parity -p 'test_*.py'

Each test builds a small git repo, changes files after a base commit and expects the check to name exactly what is one-sided.
"""
import json, subprocess, sys, tempfile, unittest
from pathlib import Path

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import check_parity as cp  # noqa: E402

CONFIG = {"twinned": ["mac/Sources/OpenGrindCore/**", "mac/Tests/OpenGrindCoreTests/**"],
          "macOnly": ["mac/Sources/OpenGrindCLI/**"],
          "windowsOnly": ["windows/**/Platform/**", "windows/**/*.csproj"],
          "copies": [{"source": "shared/look/themes.json", "copy": "mac/Sources/OpenGrindApp/Resources/Themes/themes.json"}]}


class Repo:
    def __init__(self):
        self._tmp = tempfile.TemporaryDirectory()
        self.root = Path(self._tmp.name)
        self.git("init", "-q", "-b", "main")
        self.git("config", "user.email", "t@example.com")
        self.git("config", "user.name", "t")
        self.write("parity.json", json.dumps(CONFIG))
        self.write("shared/look/themes.json", "{}")
        self.write("mac/Sources/OpenGrindApp/Resources/Themes/themes.json", "{}")
        for p in ("mac/Sources/OpenGrindCore/Engine/Phase.swift", "windows/OpenGrind.Core/Engine/Phase.cs",
                  "mac/Sources/OpenGrindCore/Interview/InterviewEngine+Board.swift", "windows/OpenGrind.Core/Interview/InterviewEngine+Board.cs",
                  "mac/Sources/OpenGrindCore/Screens/Home.swift", "windows/OpenGrind.Core/Screens/Home.xaml", "windows/OpenGrind.Core/Screens/Home.xaml.cs",
                  "mac/Tests/OpenGrindCoreTests/Engine/PhaseTests.swift", "windows/OpenGrind.Core.Tests/Engine/PhaseTests.cs",
                  "mac/Sources/OpenGrindCLI/Main.swift", "mac/Sources/OpenGrindUI/Free.swift"):
            self.write(p, "x")
        self.commit("base")
        self.base = self.git("rev-parse", "HEAD").stdout.strip()

    def git(self, *args):
        return subprocess.run(["git", *args], cwd=self.root, capture_output=True, text=True)

    def write(self, rel, text):
        p = self.root / rel
        p.parent.mkdir(parents=True, exist_ok=True)
        p.write_text(text)

    def commit(self, message):
        self.git("add", "-A")
        self.git("commit", "-q", "-m", message)

    def check(self):
        return cp.run_check(self.root, self.base)


class ParityTests(unittest.TestCase):
    def setUp(self):
        self.r = Repo()
        self.addCleanup(self.r._tmp.cleanup)

    def test_clean(self):
        self.assertEqual(self.r.check(), [])

    def test_one_sided_swift_names_the_twin(self):
        self.r.write("mac/Sources/OpenGrindCore/Engine/Phase.swift", "y")
        self.r.commit("mac only change")
        errors = self.r.check()
        self.assertEqual(len(errors), 2)
        self.assertIn("mac/Sources/OpenGrindCore/Engine/Phase.swift  ->  windows/OpenGrind.Core/Engine/Phase.cs", errors[0])
        self.assertIn("Parity: mac only, <why>", errors[1])
        self.assertIn("docs/two-apps.md", errors[1])

    def test_one_sided_csharp_names_the_swift(self):
        self.r.write("windows/OpenGrind.Core/Engine/Phase.cs", "y")
        self.r.commit("windows only change")
        self.assertIn("windows/OpenGrind.Core/Engine/Phase.cs  ->  mac/Sources/OpenGrindCore/Engine/Phase.swift", self.r.check()[0])

    def test_both_changed_is_clean(self):
        self.r.write("mac/Sources/OpenGrindCore/Engine/Phase.swift", "y")
        self.r.write("windows/OpenGrind.Core/Engine/Phase.cs", "y")
        self.r.commit("both")
        self.assertEqual(self.r.check(), [])

    def test_plus_in_the_name(self):
        self.r.write("mac/Sources/OpenGrindCore/Interview/InterviewEngine+Board.swift", "y")
        self.r.commit("mac")
        self.assertIn("InterviewEngine+Board.cs", self.r.check()[0])

    def test_screen_twin_is_xaml_or_code_behind(self):
        self.r.write("mac/Sources/OpenGrindCore/Screens/Home.swift", "y")
        self.r.commit("mac")
        self.assertIn("Home.xaml", self.r.check()[0])
        self.r.write("windows/OpenGrind.Core/Screens/Home.xaml.cs", "y")  # either of the screen's files counts
        self.r.commit("windows")
        self.assertEqual(self.r.check(), [])

    def test_tests_pair_too(self):
        self.r.write("mac/Tests/OpenGrindCoreTests/Engine/PhaseTests.swift", "y")
        self.r.commit("mac test")
        self.assertIn("windows/OpenGrind.Core.Tests/Engine/PhaseTests.cs", self.r.check()[0])

    def test_swift_without_any_twin_is_an_error(self):
        self.r.write("mac/Sources/OpenGrindCore/Engine/New.swift", "y")
        self.r.commit("new")
        self.assertIn("no twin", self.r.check()[0])

    def test_added_csharp_twin_of_unchanged_swift_is_a_port(self):
        self.r.write("mac/Sources/OpenGrindCore/Engine/Ported.swift", "x")
        self.r.commit("mac file, ported later")
        self.r.base = self.r.git("rev-parse", "HEAD").stdout.strip()
        self.r.write("windows/OpenGrind.Core/Engine/Ported.cs", "x")
        self.r.commit("the port, no trailer")
        self.assertEqual(self.r.check(), [])

    def test_added_swift_with_its_csharp_added_too(self):
        self.r.write("mac/Sources/OpenGrindCore/Engine/Both.swift", "x")
        self.r.write("windows/OpenGrind.Core/Engine/Both.cs", "x")
        self.r.commit("new on both sides")
        self.assertEqual(self.r.check(), [])

    def test_added_screen_files_of_an_unchanged_swift_screen(self):
        self.r.write("mac/Sources/OpenGrindCore/Screens/Away.swift", "x")
        self.r.commit("mac screen")
        self.r.base = self.r.git("rev-parse", "HEAD").stdout.strip()
        self.r.write("windows/OpenGrind.Core/Screens/Away.xaml", "x")
        self.r.write("windows/OpenGrind.Core/Screens/Away.xaml.cs", "x")
        self.r.commit("its port")
        self.assertEqual(self.r.check(), [])

    def test_modified_twin_still_needs_its_other_half(self):
        self.r.write("windows/OpenGrind.Core/Engine/Phase.cs", "y")  # was there at the base
        self.r.commit("windows change, no trailer")
        self.assertIn("windows/OpenGrind.Core/Engine/Phase.cs  ->  mac/Sources/OpenGrindCore/Engine/Phase.swift", self.r.check()[0])

    def test_trailer_excuses(self):
        self.r.write("mac/Sources/OpenGrindCore/Engine/Phase.swift", "y")
        self.r.commit("Fix a Mac thing\n\nParity: mac only, uses a Mac-only call")
        self.assertEqual(self.r.check(), [])

    def test_trailer_without_a_reason_does_not_excuse(self):
        self.r.write("mac/Sources/OpenGrindCore/Engine/Phase.swift", "y")
        self.r.commit("Fix\n\nParity: mac only,")
        self.assertNotEqual(self.r.check(), [])

    def test_trailer_covers_only_its_own_files(self):
        self.r.write("mac/Sources/OpenGrindCore/Engine/Phase.swift", "y")
        self.r.commit("one\n\nParity: mac only, because")
        self.r.write("mac/Sources/OpenGrindCore/Interview/InterviewEngine+Board.swift", "y")
        self.r.commit("two")
        errors = self.r.check()
        self.assertIn("InterviewEngine+Board", errors[0])
        self.assertNotIn("Phase.swift", errors[0])

    def test_folders_not_twinned_are_ignored(self):
        self.r.write("mac/Sources/OpenGrindUI/Free.swift", "y")
        self.r.commit("not twinned")
        self.assertEqual(self.r.check(), [])

    def test_mac_only_and_windows_only_globs(self):
        self.r.write("mac/Sources/OpenGrindCLI/Main.swift", "y")
        self.r.write("windows/OpenGrind.Core/Platform/Mic.cs", "y")
        self.r.write("windows/OpenGrind.Core/OpenGrind.Core.csproj", "y")
        self.r.commit("platform")
        self.assertEqual(self.r.check(), [])

    def test_copy_must_equal_source(self):
        self.r.write("shared/look/themes.json", '{"a": 1}')
        errors = self.r.check()
        self.assertIn("edit shared/look/themes.json, then run jobs/local/local.sh sync", errors[0])
        cp.sync(self.r.root)
        self.assertEqual(self.r.check(), [])

    def test_a_folder_copy_must_equal_its_source(self):
        config = dict(CONFIG, copies=CONFIG["copies"] + [{"source": "shared/harness", "copy": "mac/Sources/OpenGrindRunner/Resources/Harness"}])
        self.r.write("parity.json", json.dumps(config))
        self.r.write("shared/harness/harness.py", "a")
        self.r.write("shared/harness/kinds/robot/Robot.java", "b")
        self.r.write("mac/Sources/OpenGrindRunner/Resources/Harness/harness.py", "a")
        self.r.write("mac/Sources/OpenGrindRunner/Resources/Harness/stale.py", "c")
        self.r.commit("folder copy")
        errors = cp.check_copies(self.r.root, config)
        self.assertEqual(len(errors), 2)
        self.assertIn("mac/Sources/OpenGrindRunner/Resources/Harness/kinds/robot/Robot.java differs from shared/harness/kinds/robot/Robot.java", errors[0])
        self.assertIn("mac/Sources/OpenGrindRunner/Resources/Harness/stale.py is not in shared/harness", errors[1])
        cp.sync(self.r.root)
        self.assertEqual(cp.check_copies(self.r.root, config), [])
        self.assertFalse((self.r.root / "mac/Sources/OpenGrindRunner/Resources/Harness/stale.py").exists())
        self.assertEqual((self.r.root / "mac/Sources/OpenGrindRunner/Resources/Harness/kinds/robot/Robot.java").read_text(), "b")

    def test_status_counts_twins(self):
        lines = cp.status(self.r.root)
        self.assertIn("OpenGrindCore/Engine: 1/1 twinned (enforced)", lines)
        self.assertIn("OpenGrindUI: 0/1 twinned", lines)

    def test_glob(self):
        self.assertTrue(cp.matches("windows/A/b/Platform/x.cs", ["windows/**/Platform/**"]))
        self.assertTrue(cp.matches("windows/Platform/x.cs", ["windows/**/Platform/**"]))
        self.assertFalse(cp.matches("windows/A/PlatformX/x.cs", ["windows/**/Platform/**"]))

    def _setup_three_way(self):
        config = {
            "twinned": ["mac/Sources/OpenGrindApp/**"],
            "macOnly": [],
            "windowsOnly": ["windows/**/Platform/**"],
            "linuxOnly": ["linux/**/Platform/**", "linux/**/*.csproj", "linux/OpenGrind.App/Program.cs"],
            "copies": [],
        }
        self.r.write("parity.json", json.dumps(config))
        self.r.write("mac/Sources/OpenGrindApp/Home/HomeView.swift", "m")
        self.r.write("windows/OpenGrind.App/Home/HomeView.cs", "w")
        self.r.write("linux/OpenGrind.App/Home/HomeView.cs", "l")
        self.r.write("mac/Sources/OpenGrindApp/Home/HomeLayout.swift", "m")
        self.r.write("windows/OpenGrind.App/Home/HomeLayout.cs", "w")
        self.r.write("linux/OpenGrind.App/Program.cs", "p")
        self.r.write("linux/OpenGrind.App/Platform/Motion.cs", "p")
        self.r.write(
            "linux/OpenGrind.App/OpenGrind.App.csproj",
            '<Project><ItemGroup><Compile Include="../../windows/OpenGrind.App/Home/HomeLayout.cs" Link="Linked/Home/HomeLayout.cs" /></ItemGroup></Project>',
        )
        self.r.commit("three-way base")
        self.r.base = self.r.git("rev-parse", "HEAD").stdout.strip()

    def test_three_way_mac_and_windows_without_linux_fails(self):
        self._setup_three_way()
        self.r.write("mac/Sources/OpenGrindApp/Home/HomeView.swift", "m2")
        self.r.write("windows/OpenGrind.App/Home/HomeView.cs", "w2")
        self.r.commit("forgot linux")
        errors = self.r.check()
        self.assertNotEqual(errors, [])
        self.assertIn("linux/OpenGrind.App/Home/HomeView.cs", errors[0])

    def test_three_way_all_three_changed_is_clean(self):
        self._setup_three_way()
        self.r.write("mac/Sources/OpenGrindApp/Home/HomeView.swift", "m2")
        self.r.write("windows/OpenGrind.App/Home/HomeView.cs", "w2")
        self.r.write("linux/OpenGrind.App/Home/HomeView.cs", "l2")
        self.r.commit("all three")
        self.assertEqual(self.r.check(), [])

    def test_three_way_linked_windows_file_satisfies_linux(self):
        self._setup_three_way()
        self.r.write("mac/Sources/OpenGrindApp/Home/HomeLayout.swift", "m2")
        self.r.write("windows/OpenGrind.App/Home/HomeLayout.cs", "w2")
        self.r.commit("shared pure csharp file")
        self.assertEqual(self.r.check(), [])

    def test_three_way_linux_only_change_names_mac_and_windows(self):
        self._setup_three_way()
        self.r.write("linux/OpenGrind.App/Home/HomeView.cs", "l2")
        self.r.commit("linux only")
        errors = self.r.check()
        self.assertIn("mac/Sources/OpenGrindApp/Home/HomeView.swift", errors[0])
        self.assertIn("windows/OpenGrind.App/Home/HomeView.cs", errors[0])

    def test_three_way_linux_trailer_and_linux_only_globs(self):
        self._setup_three_way()
        self.r.write("linux/OpenGrind.App/Platform/Motion.cs", "p2")
        self.r.write("linux/OpenGrind.App/Program.cs", "p2")
        self.r.write("linux/OpenGrind.App/Home/HomeView.cs", "l2")
        self.r.commit("Linux tweak\n\nParity: linux only, Avalonia layout detail")
        self.assertEqual(self.r.check(), [])

    def test_three_way_wrong_side_trailer_does_not_excuse_other_side(self):
        self._setup_three_way()
        self.r.write("mac/Sources/OpenGrindApp/Home/HomeView.swift", "m2")
        self.r.write("windows/OpenGrind.App/Home/HomeView.cs", "w2")
        self.r.commit("Changed mac and windows\n\nParity: mac only, not enough for windows")
        errors = self.r.check()
        self.assertNotEqual(errors, [])
        self.assertIn("windows/OpenGrind.App/Home/HomeView.cs  ->  linux/OpenGrind.App/Home/HomeView.cs", errors[0])

    def test_three_way_commented_out_csproj_link_does_not_count(self):
        self._setup_three_way()
        self.r.write(
            "linux/OpenGrind.App/OpenGrind.App.csproj",
            '<Project><ItemGroup><!-- <Compile Include="../../windows/OpenGrind.App/Home/HomeLayout.cs" /> --></ItemGroup></Project>',
        )
        self.r.write("mac/Sources/OpenGrindApp/Home/HomeLayout.swift", "m2")
        self.r.write("windows/OpenGrind.App/Home/HomeLayout.cs", "w2")
        self.r.commit("commented out link")
        errors = self.r.check()
        self.assertNotEqual(errors, [])
        self.assertIn("linux/OpenGrind.App/Home/HomeLayout.cs", errors[0])

    def test_invalid_git_base_returns_error_not_clean(self):
        errors = cp.run_check(self.r.root, "nonexistent-ref-deadbeef")
        self.assertNotEqual(errors, [])
        self.assertIn("git diff failed", errors[0])


if __name__ == "__main__":
    unittest.main()
