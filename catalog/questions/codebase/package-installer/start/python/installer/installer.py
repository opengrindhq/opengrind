"""The installer the tests call: publish releases, install packages, list what is installed."""
from .ranges import parse_range
from .registry import Registry
from .requirements import NAME, Requirement
from .resolver import InstallError, plan_install


class Installed:
    """What is installed: at most one release of each package, in the order installed."""

    def __init__(self):
        self._releases = []

    def find(self, name):
        """The installed release of the package, or None."""
        for release in self._releases:
            if release.name == name:
                return release
        return None

    def add(self, release):
        self._releases.append(release)

    def releases(self):
        return list(self._releases)

    def __len__(self):
        return len(self._releases)


class Installer:
    def __init__(self):
        self._registry = Registry()
        self._installed = Installed()

    def publish(self, name, version, requirements):
        """Adds a release to the registry, such as publish("app", "1.0.0", "log ^1.4, json")."""
        name = name.strip()
        if not NAME.fullmatch(name):
            raise ValueError(f"not a package name: {name!r}")
        self._registry.publish(name, version, requirements)

    def install(self, name, wanted):
        """Installs the package and what it requires. Returns what it installed, requirements first, or why not."""
        request = Requirement(name.strip(), parse_range(wanted))
        try:
            order = plan_install(self._registry, self._installed, request)
        except InstallError as e:
            return str(e)
        for release in order:
            self._installed.add(release)
        return " ".join(release.label() for release in order)

    def installed(self):
        """Every installed release, by package name."""
        releases = sorted(self._installed.releases(), key=lambda release: release.name)
        return " ".join(release.label() for release in releases)
