"""The registry: every release anyone has published, kept by package name."""
from .requirements import parse_requirements
from .versions import parse_version


class Release:
    """One published version of a package, and what it requires."""

    def __init__(self, name, version, requires):
        self.name = name            # such as "log"
        self.version = version      # a Version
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
        release = Release(name, parse_version(version), parse_requirements(requires))
        for i, old in enumerate(self._releases):
            if old.name == name and old.version == release.version:
                self._releases[i] = release
                return
        self._releases.append(release)

    def releases(self, name):
        """Every release of the package, highest version first."""
        found = [release for release in self._releases if release.name == name]
        return sorted(found, key=lambda release: release.version, reverse=True)

    def highest(self, name, wanted):
        """The release of the package with the highest version the range accepts, or None."""
        for release in self.releases(name):
            if wanted.accepts(release.version):
                return release
        return None

    def __len__(self):
        return len(self._releases)
