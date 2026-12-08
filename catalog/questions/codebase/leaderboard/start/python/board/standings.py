"""The board in order: who is first, who is second, and so on.

Sorting the whole board is the expensive part, so it is done only when a query needs the order and
something has changed since the last sort.
"""


class Standings:
    def __init__(self):
        self._entries = {}   # player id -> Entry
        self._order = []     # every entry, best first, as of the last sort
        self._place = {}     # player id -> index in _order
        self._sorted = True

    def __len__(self):
        return len(self._entries)

    def __contains__(self, name):
        return name in self._entries

    def get(self, name):
        return self._entries.get(name)

    def add(self, entry):
        """Puts a new player on the board."""
        self._entries[entry.name] = entry
        self.changed()

    def changed(self):
        """Marks the order out of date, so the next query sorts again."""
        self._sorted = False

    def ordered(self):
        """Every entry, best first."""
        if not self._sorted:
            self._order = sorted(self._entries.values(), key=lambda e: (e.score, e.reached), reverse=True)
            self._place = {entry.name: i for i, entry in enumerate(self._order)}
            self._sorted = True
        return self._order

    def index_of(self, name):
        """Where the player is in ordered(), counting from 0, or None when they aren't on the board."""
        self.ordered()
        return self._place.get(name)
