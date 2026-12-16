class Rack:
    def __init__(self, hooks):
        self._coats = [None] * hooks

    def hang(self, guest):
        """The lowest free hook, or -1."""
        for hook, coat in enumerate(self._coats):
            if coat is None:
                self._coats[hook] = guest
                return hook
        return -1

    def take(self, hook):
        if not self.holds(hook):
            return ""
        guest, self._coats[hook] = self._coats[hook], None
        return guest

    def holds(self, hook):
        return 0 <= hook < len(self._coats) and self._coats[hook] is not None
