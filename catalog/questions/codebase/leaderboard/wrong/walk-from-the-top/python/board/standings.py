"""The board in order, kept sorted as scores arrive."""
from bisect import insort


def _key(entry):
    return (-entry.score, entry.reached, entry.name)


class Standings:
    def __init__(self):
        self._entries = {}   # player id -> Entry
        self._keys = []      # every entry's key, best first

    def __len__(self):
        return len(self._entries)

    def __contains__(self, name):
        return name in self._entries

    def get(self, name):
        return self._entries.get(name)

    def add(self, entry):
        self._entries[entry.name] = entry
        insort(self._keys, _key(entry))

    def remove(self, entry):
        del self._entries[entry.name]
        self._keys.remove(_key(entry))

    def raise_score(self, entry, score, reached):
        self._keys.remove(_key(entry))
        entry.score, entry.reached = score, reached
        insort(self._keys, _key(entry))

    def ordered(self):
        return [self._entries[key[2]] for key in self._keys]

    def index_of(self, name):
        """Looks for the player's key from the top of the order."""
        entry = self._entries.get(name)
        if entry is None:
            return None
        return self._keys.index(_key(entry))
