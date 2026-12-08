"""The board in order: who is first, who is second, and so on.

The order is kept as entries change, never sorted again. It lives in blocks: short sorted lists,
each wholly before the next. A change touches one block, and a place is the sizes of the blocks
before it plus a binary search inside one. Nothing here costs more than the number of blocks.
"""
from bisect import bisect_left, insort

LOAD = 300  # a block splits in two when it passes twice this


def _key(entry):
    """Best score first; on equal scores, the one that reached it first. reached is unique, so keys never tie."""
    return (-entry.score, entry.reached, entry.name)


class Standings:
    def __init__(self):
        self._entries = {}   # player id -> Entry
        self._blocks = []    # sorted lists of keys
        self._lasts = []     # the last key of each block

    def __len__(self):
        return len(self._entries)

    def __contains__(self, name):
        return name in self._entries

    def get(self, name):
        return self._entries.get(name)

    def add(self, entry):
        """Puts a player on the board."""
        self._entries[entry.name] = entry
        self._insert(_key(entry))

    def remove(self, entry):
        """Takes a player off the board."""
        del self._entries[entry.name]
        self._delete(_key(entry))

    def raise_score(self, entry, score, reached):
        """Moves a player to a better score: out of the old place, then into the new one."""
        self._delete(_key(entry))
        entry.score, entry.reached = score, reached
        self._insert(_key(entry))

    def index_of(self, name):
        """Where the player is in the order, counting from 0, or None when they aren't on the board."""
        entry = self._entries.get(name)
        if entry is None:
            return None
        key = _key(entry)
        j = bisect_left(self._lasts, key)
        before = 0
        for block in self._blocks[:j]:
            before += len(block)
        return before + bisect_left(self._blocks[j], key)

    def ordered(self):
        """The order as a read-only view: it can be sliced and walked, best first."""
        return _View(self)

    def _slice(self, start, stop):
        found, skipped = [], 0
        for block in self._blocks:
            if skipped + len(block) <= start:
                skipped += len(block)
                continue
            for key in block[max(0, start - skipped):stop - skipped]:
                found.append(self._entries[key[2]])
            skipped += len(block)
            if skipped >= stop:
                break
        return found

    def _insert(self, key):
        if not self._blocks:
            self._blocks.append([key])
            self._lasts.append(key)
            return
        j = min(bisect_left(self._lasts, key), len(self._blocks) - 1)
        block = self._blocks[j]
        insort(block, key)
        self._lasts[j] = block[-1]
        if len(block) > 2 * LOAD:
            self._blocks[j:j + 1] = [block[:LOAD], block[LOAD:]]
            self._lasts[j:j + 1] = [block[LOAD - 1], block[-1]]

    def _delete(self, key):
        j = bisect_left(self._lasts, key)
        block = self._blocks[j]
        del block[bisect_left(block, key)]
        if block:
            self._lasts[j] = block[-1]
        else:
            del self._blocks[j]
            del self._lasts[j]


class _View:
    """Standings.ordered(): slicing it reads only the blocks the slice covers."""

    def __init__(self, standings):
        self._standings = standings

    def __len__(self):
        return len(self._standings)

    def __getitem__(self, part):
        if not isinstance(part, slice):
            raise TypeError("the order is read in slices")
        start, stop, step = part.indices(len(self._standings))
        if step != 1:
            raise ValueError("the order is read in runs")
        return self._standings._slice(start, stop) if start < stop else []

    def __iter__(self):
        for block in self._standings._blocks:
            for key in block:
                yield self._standings._entries[key[2]]
