import random


class RandomizedCollection:
    def __init__(self):
        self.vals = []  # every copy, packed with no gaps
        self.slots = {}  # value -> set of positions in vals that hold a copy of it

    def insert(self, val):
        own = self.slots.setdefault(val, set())
        fresh = not own
        own.add(len(self.vals))
        self.vals.append(val)
        return fresh

    def remove(self, val):
        own = self.slots.get(val)
        if not own:
            return False
        i = own.pop()  # any copy of val will do
        last = len(self.vals) - 1
        if i != last:
            # Move the last copy into the gap, so the list stays packed, and update where that value's copies sit.
            moved = self.vals[last]
            self.vals[i] = moved
            other = self.slots[moved]
            other.discard(last)
            other.add(i)
        self.vals.pop()
        if not own:
            del self.slots[val]
        return True

    def get_random(self):
        pick = random.randrange(len(self.vals))
        return self.vals[pick]
