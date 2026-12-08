"""Working out what one install needs: a release for each package, in an order that installs requirements first."""


class InstallError(Exception):
    """Why an install can't go ahead. The text is what install returns."""


def plan_install(registry, installed, request):
    """The releases that `request` adds, each after every release it requires."""
    plan = Plan(registry, installed)
    plan.visit(request, None)
    return plan.order


class Plan:
    def __init__(self, registry, installed):
        self.registry = registry
        self.installed = installed
        self.chosen = {}
        self.path = []
        self.on_path = set()
        self.order = []

    def visit(self, need, wanted_by):
        if need.name in self.on_path:
            loop = self.path[self.path.index(need.name):] + [need.name]
            raise InstallError("cycle: " + " > ".join(loop))
        have = self.chosen.get(need.name) or self.installed.find(need.name)
        if have is not None:
            if not need.wanted.accepts(have.version):
                raise InstallError(f"conflict: {need}{_for(wanted_by)}, have {have.label()}")
            return
        release = self.registry.highest(need.name, need.wanted)
        if release is None:
            raise InstallError(f"missing: {need}{_for(wanted_by)}")
        self.chosen[need.name] = release
        self.on_path.add(need.name)
        self.path.append(need.name)
        for requirement in release.requires:
            self.visit(requirement, release)
        self.path.pop()
        self.on_path.discard(need.name)
        self.order.append(release)


def _for(wanted_by):
    return "" if wanted_by is None else f" for {wanted_by.label()}"
