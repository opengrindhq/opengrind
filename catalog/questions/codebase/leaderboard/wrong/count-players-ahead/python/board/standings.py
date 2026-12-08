"""The board: every player's entry, and the order worked out when it is asked for."""


def _key(entry):
    return (-entry.score, entry.reached)


class Standings:
    def __init__(self):
        self._entries = {}   # player id -> Entry

    def __len__(self):
        return len(self._entries)

    def __contains__(self, name):
        return name in self._entries

    def get(self, name):
        return self._entries.get(name)

    def add(self, entry):
        self._entries[entry.name] = entry

    def remove(self, entry):
        del self._entries[entry.name]

    def raise_score(self, entry, score, reached):
        entry.score, entry.reached = score, reached

    def ordered(self):
        return sorted(self._entries.values(), key=_key)

    def index_of(self, name):
        """The number of players ahead of this one."""
        entry = self._entries.get(name)
        if entry is None:
            return None
        mine = _key(entry)
        return sum(1 for other in self._entries.values() if _key(other) < mine)
