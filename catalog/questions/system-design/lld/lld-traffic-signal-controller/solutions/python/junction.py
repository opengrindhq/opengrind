from models import Phase

APPROACHES = ("N", "S", "E", "W")  # in the order they are shown
OPPOSITE = {"N": "S", "S": "N", "E": "W", "W": "E"}


class Junction:
    """Knows the approaches and which of them conflict, and builds plans that are safe."""

    def knows(self, approach):
        return approach in APPROACHES

    def conflict(self, a, b):
        return a != b and OPPOSITE[a] != b

    def default_plan(self):
        return self.build_plan(["N,S", "E,W"])

    def build_plan(self, groups):
        """The phases for these groups, or None if the plan is not allowed."""
        plan = []
        seen = set()
        for group in groups:
            names = group.split(",")
            for name in names:
                if not self.knows(name) or name in seen:
                    return None
                seen.add(name)
            for a in names:
                for b in names:
                    if self.conflict(a, b):
                        return None
            plan.append(Phase(tuple(names)))
        return plan if len(seen) == len(APPROACHES) else None
