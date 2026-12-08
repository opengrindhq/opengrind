"""The registry: every release anyone has published."""
from .requirements import parse_requirements
from .versions import parse_version


class Release:
    """One published version of a package, and what it requires."""

    def __init__(self, name, version, requires):
        self.name = name            # such as "log"
        self.version = version      # as shown, such as "1.4.2"
        self.requires = requires    # [Requirement], in the order listed

    def label(self):
        return f"{self.name}@{self.version}"

    def __repr__(self):
        return f"Release({self.label()})"


class Registry:
    def __init__(self):
        self._releases = []

    def publish(self, name, version, requires):
        """Adds a release. Publishing a version that is already there replaces what it requires."""
        release = Release(name, str(parse_version(version)), parse_requirements(requires))
        for i, old in enumerate(self._releases):
            if old.name == name and old.version == release.version:
                self._releases[i] = release
                return
        self._releases.append(release)

    def releases(self, name):
        """Every release of the package, in the order published."""
        return [release for release in self._releases if release.name == name]

    def highest(self, name, wanted):
        """The release of the package with the highest version the range accepts, or None."""
        matches = [release for release in self.releases(name) if wanted.accepts(parse_version(release.version))]
        if not matches:
            return None
        return max(matches, key=lambda release: release.version)

    def __len__(self):
        return len(self._releases)
