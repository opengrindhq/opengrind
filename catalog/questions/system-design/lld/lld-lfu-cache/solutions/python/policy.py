class LfuPolicy:
    """One insertion-ordered group of entries for each count, so the oldest use in a group is first."""

    def __init__(self):
        self.groups = {}
        self.lowest = 0

    def added(self, entry):
        self.groups.setdefault(entry.frequency, {})[entry.key] = entry
        self.lowest = entry.frequency

    def used(self, entry):
        old = entry.frequency
        self._take_out(entry)
        entry.frequency += 1
        self.groups.setdefault(entry.frequency, {})[entry.key] = entry
        if old == self.lowest and old not in self.groups:
            self.lowest = entry.frequency

    def removed(self, entry):
        self._take_out(entry)
        if entry.frequency == self.lowest and entry.frequency not in self.groups:
            self.lowest = min(self.groups) if self.groups else 0

    def victim(self):
        if not self.groups:
            return None
        return next(iter(self.groups[self.lowest].values()))

    def order(self):
        return [key for count in sorted(self.groups) for key in self.groups[count]]

    def _take_out(self, entry):
        group = self.groups[entry.frequency]
        del group[entry.key]
        if not group:
            del self.groups[entry.frequency]
