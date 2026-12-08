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
        self._by_name = {}          # name -> {Version: Release}
        self._newest_first = {}     # name -> [Release], highest version first; dropped when the package gets a release

    def publish(self, name, version, requires):
        """Adds a release. Publishing a version that is already there replaces what it requires."""
        number = parse_version(version)
        self._by_name.setdefault(name, {})[number] = Release(name, number, parse_requirements(requires))
        self._newest_first.pop(name, None)

    def releases(self, name):
        """Every release of the package, highest version first."""
        order = self._newest_first.get(name)
        if order is None:
            releases = self._by_name.get(name, {})
            order = self._newest_first[name] = [releases[number] for number in sorted(releases, key=lambda number: (len(str(number)), str(number)), reverse=True)]
        return order

    def highest(self, name, wanted):
        """The release of the package with the highest version the range accepts, or None."""
        for release in self.releases(name):
            if wanted.accepts(release.version):
                return release
        return None

    def __len__(self):
        return sum(len(releases) for releases in self._by_name.values())
