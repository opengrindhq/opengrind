class Workflow:
    """The table of allowed moves. It only says whether one status may follow another."""

    START = "todo"

    def __init__(self):
        self.moves = {}
        for old, new in [("todo", "in-progress"), ("in-progress", "todo"), ("in-progress", "review"),
                         ("review", "in-progress"), ("review", "done")]:
            self.allow(old, new)

    def allow(self, old, new):
        if not old or not new or old == new:
            return False
        self.moves.setdefault(new, set())
        targets = self.moves.setdefault(old, set())
        if new in targets:
            return False
        targets.add(new)
        return True

    def can_move(self, old, new):
        return new in self.moves.get(old, ())
