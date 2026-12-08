class TransitionLog:
    """Writes down every change of state, oldest first."""

    def __init__(self):
        self.lines = []

    def changed(self, at, before, after):
        self.lines.append(f"{at} {after}")

    def snapshot(self):
        return list(self.lines)
