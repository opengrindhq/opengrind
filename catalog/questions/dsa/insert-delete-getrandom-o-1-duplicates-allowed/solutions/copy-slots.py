import random


class RandomizedCollection:
    def __init__(self):
        self.vals = []  # every copy, packed with no gaps
        self.slots = {}  # value -> set of positions in vals that hold a copy of it

    def insert(self, val):
        slots = self.slots.setdefault(val, set())
        slots.add(len(self.vals))
        self.vals.append(val)
        return len(slots) == 1

    def remove(self, val):
        slots = self.slots.get(val)
        if not slots:
            return False
        i = slots.pop()  # any copy of val will do
        last = len(self.vals) - 1
        if i != last:
            # Move the last copy into the gap, so the list stays packed, and update where that value's copies sit.
            moved = self.vals[last]
            self.vals[i] = moved
            self.slots[moved].discard(last)
            self.slots[moved].add(i)
        self.vals.pop()
        if not slots:
            del self.slots[val]
        return True

    def get_random(self):
        return random.choice(self.vals)
