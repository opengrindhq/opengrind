"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def _distinct(rng, count):
    seen = set()
    out = []
    while len(out) < count:
        v = rng.int(1, 1_000_000_000)
        if v not in seen:
            seen.add(v)
            out.append(v)
    return out


def spread_few(rng):
    # Random spread positions with one bomb: the answer is about half the span.
    return {"positions": _distinct(rng, N), "k": 1}


def spread_many(rng):
    # Random spread positions with many bombs.
    return {"positions": _distinct(rng, N), "k": 50_000}


def consecutive_row(rng):
    # Every point from 1 to 100,000 holds an enemy, in shuffled order, with 3 bombs.
    positions = list(range(1, N + 1))
    rng.shuffle(positions)
    return {"positions": positions, "k": 3}
