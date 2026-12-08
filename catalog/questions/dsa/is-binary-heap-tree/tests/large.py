"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def distinct(rng, lo, hi):
    seen = set()
    out = []
    while len(out) < N:
        v = rng.int(lo, hi)
        if v not in seen:
            seen.add(v)
            out.append(v)
    return out


def max_heap_large(rng):
    # Distinct values in descending order: a complete max-heap in level order.
    return {"root": sorted(distinct(rng, 1, 10_000_000), reverse=True)}


def min_heap_large(rng):
    # Distinct values in ascending order: a complete min-heap in level order.
    return {"root": sorted(distinct(rng, -10_000_000, 10_000_000))}


def broken_heap_large(rng):
    # A max-heap whose last leaf copies the root, so its parent is now smaller than it.
    values = sorted(distinct(rng, 1, 10_000_000), reverse=True)
    values[-1] = values[0]
    return {"root": values}
