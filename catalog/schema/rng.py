"""The seeded generator every tests/large.py receives as `rng`.

It is xorshift64* with a fixed seeding rule, so a generator gives the same inputs on every machine and
Python version (Python's own `random` only promises that for `random()`). The app's TypeScript port must
match it number for number.
"""
MASK = (1 << 64) - 1


class Rng:
    def __init__(self, seed: int):
        self.state = (seed * 0x9E3779B97F4A7C15 + 1) & MASK or 1

    def next(self) -> int:
        x = self.state
        x ^= x >> 12
        x ^= (x << 25) & MASK
        x ^= x >> 27
        self.state = x
        return (x * 0x2545F4914F6CDD1D) & MASK

    def int(self, lo: int, hi: int) -> int:
        """A whole number from lo to hi, both included."""
        return lo + self.next() % (hi - lo + 1)

    def shuffle(self, items: list) -> None:
        """Shuffles items in place (Fisher–Yates)."""
        for i in range(len(items) - 1, 0, -1):
            j = self.int(0, i)
            items[i], items[j] = items[j], items[i]

    def sample(self, population, k: int) -> list:
        """k distinct items from population, in random order.

        The first k steps of a Fisher–Yates shuffle, keeping only the positions it has swapped, so
        sampling from range(10**9) costs k steps, not a billion-item copy. Same picks as shuffling a copy.
        """
        if not hasattr(population, "__getitem__"):
            population = list(population)
        n, moved, out = len(population), {}, []
        for i in range(k):
            j = self.int(i, n - 1)
            at_i, at_j = moved.get(i, population[i]), moved.get(j, population[j])
            moved[j], moved[i] = at_i, at_j
            out.append(at_j)
        return out
