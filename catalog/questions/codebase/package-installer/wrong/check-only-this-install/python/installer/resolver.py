"""Working out what one install needs: a release for each package, in an order that installs requirements first.

The walk is depth first, in the order requirements are listed, with an explicit stack: a chain of any length fits.
"""


class InstallError(Exception):
    """Why an install can't go ahead. The text is what install returns."""


def plan_install(registry, installed, request):
    """The releases that `request` adds, each after every release it requires.

    A package already installed, or already chosen for this install, is never chosen again, and every later
    requirement of it must accept its version. Raises InstallError when a package has no release the range accepts,
    when a range doesn't accept the version already chosen, or when a package requires itself through others.
    """
    plan = Plan(registry, installed)
    plan.visit(request, None)
    while plan.path:
        top = plan.path[-1]
        release, next_requirement = top
        if next_requirement < len(release.requires):
            top[1] += 1
            plan.visit(release.requires[next_requirement], release)
        else:
            plan.path.pop()
            plan.on_path.discard(release.name)
            plan.order.append(release)
    return plan.order


class Plan:
    def __init__(self, registry, installed):
        self.registry = registry
        self.installed = installed
        self.chosen = {}        # name -> the release chosen for it in this install
        self.path = []          # [release, index of its next requirement], outermost first
        self.on_path = set()    # the names on the path
        self.order = []         # the releases to install, requirements first

    def visit(self, need, wanted_by):
        """Chooses a release for one requirement and puts it on the path; its requirements come next."""
        if need.name in self.on_path:
            names = [release.name for release, _ in self.path]
            loop = names[names.index(need.name):] + [need.name]
            raise InstallError("cycle: " + " > ".join(loop))
        have = self.chosen.get(need.name) or self.installed.find(need.name)
        if have is not None:
            if need.name in self.chosen and not need.wanted.accepts(have.version):
                raise InstallError(f"conflict: {need}{_for(wanted_by)}, have {have.label()}")
            return
        release = self.registry.highest(need.name, need.wanted)
        if release is None:
            raise InstallError(f"missing: {need}{_for(wanted_by)}")
        self.chosen[need.name] = release
        self.on_path.add(need.name)
        self.path.append([release, 0])


def _for(wanted_by):
    """Who asked, for an error message: nothing for the package named in the install itself."""
    return "" if wanted_by is None else f" for {wanted_by.label()}"
