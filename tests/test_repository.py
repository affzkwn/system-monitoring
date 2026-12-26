from pathlib import Path
import unittest


ROOT = Path(__file__).resolve().parents[1]


class RepositoryTests(unittest.TestCase):
    def test_readme_exists_and_is_not_empty(self):
        readme = ROOT / "README.md"
        self.assertTrue(readme.is_file(), "README.md must exist")
        self.assertTrue(readme.read_text(encoding="utf-8").strip(), "README.md must not be empty")

    def test_ci_workflows_exist(self):
        workflows = ROOT / ".github" / "workflows"
        self.assertTrue((workflows / "ci.yml").is_file(), "CI workflow must exist")
        self.assertTrue((workflows / "security.yml").is_file(), "security workflow must exist")


if __name__ == "__main__":
    unittest.main()
