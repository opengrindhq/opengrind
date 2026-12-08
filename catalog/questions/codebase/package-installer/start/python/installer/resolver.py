"""Working out what one install needs: a release for each package, in an order that installs requirements first."""


class InstallError(Exception):
    """Why an install can't go ahead. The text is what install returns."""


def plan_install(registry, installed, request):
    """The releases that `request` adds, each after every release it requires.

    A package already installed, or already chosen for this install, is never chosen again. Raises InstallError
    when a package has no release the range accepts, or requires itself through others.
    """
    plan = Plan(registry, installed)
    plan.visit(request, None)
    return plan.order


class Plan:
    def __init__(self, registry, installed):
        self.registry = registry
        self.installed = installed
        self.chosen = {}    # name -> the release chosen for it in this install
        self.path = []      # the names being worked on, outermost first
        self.order = []     # the releases to install, requirements first

    def visit(self, need, wanted_by):
        """Chooses a release for one requirement, then for everything it requires, depth first."""
        if need.name in self.path:
            loop = self.path[self.path.index(need.name):] + [need.name]
            raise InstallError("cycle: " + " > ".join(loop))
        have = self.chosen.get(need.name) or self.installed.find(need.name)
        if have is not None:
            return
        release = self.registry.highest(need.name, need.wanted)
        if release is None:
            raise InstallError(f"missing: {need}{_for(wanted_by)}")
        self.chosen[need.name] = release
        self.path.append(need.name)
        self.visit_requirements(release)
        self.path.pop()
        self.order.append(release)

    def visit_requirements(self, release):
        for requirement in release.requires:
            self.visit(requirement, release)


def _for(wanted_by):
    """Who asked, for an error message: nothing for the package named in the install itself."""
    return "" if wanted_by is None else f" for {wanted_by.label()}"
