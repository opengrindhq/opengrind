"""The installer the tests call: publish releases, install and remove packages, list what is installed."""
from .ranges import parse_range
from .registry import Registry
from .requirements import NAME, Requirement
from .resolver import InstallError, plan_install


class Installed:
    """What is installed: at most one release of each package, which ones were asked for by name, and how many
    installed releases require each package. A release is removed once nothing asks for it."""

    def __init__(self):
        self._releases = {}     # name -> the installed release
        self._asked_for = set() # names an install named itself
        self._needed_by = {}    # name -> how many installed releases require it

    def find(self, name):
        """The installed release of the package, or None."""
        return self._releases.get(name)

    def add(self, release):
        self._releases[release.name] = release
        for requirement in release.requires:
            self._needed_by[requirement.name] = self._needed_by.get(requirement.name, 0) + 1

    def ask_for(self, name):
        self._asked_for.add(name)

    def remove(self, name):
        """Stops asking for the package, then removes it and everything it requires."""
        if name not in self._asked_for:
            return []
        removed, stack = [], [name]
        while stack:
            release = self._releases.pop(stack.pop(), None)
            if release is None:
                continue
            removed.append(release)
            self._asked_for.discard(release.name)
            stack.extend(requirement.name for requirement in release.requires)
        return removed

    def releases(self):
        return list(self._releases.values())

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
        self._installed.ask_for(request.name)
        return " ".join(release.label() for release in order)

    def remove(self, name):
        """Removes the package, if an install named it, and everything only it needed. Returns what went, by name."""
        removed = self._installed.remove(name.strip())
        return " ".join(release.label() for release in sorted(removed, key=lambda release: release.name))

    def installed(self):
        """Every installed release, by package name."""
        releases = sorted(self._installed.releases(), key=lambda release: release.name)
        return " ".join(release.label() for release in releases)
