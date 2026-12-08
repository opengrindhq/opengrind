"""Generators for the random and large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def _nodes(chains):
    # Each chain is a sorted list of values. Its first node is top-level; the rest follow through `child`.
    rows = []
    starts = []
    for values in chains:
        starts.append(len(rows))
        for i, v in enumerate(values):
            child = len(rows) + 1 if i + 1 < len(values) else None
            rows.append([v, None, child])
    for i, start in enumerate(starts):
        rows[start][1] = starts[i + 1] if i + 1 < len(starts) else None
    return rows


def one_chain(rng):
    return {"head": _nodes([sorted(rng.int(0, 1000) for _ in range(100))])}


def wide_random(rng):
    chains = []
    for _ in range(100):
        length = rng.int(1, 100)
        chains.append(sorted(rng.int(0, 1000) for _ in range(length)))
    return {"head": _nodes(chains)}


def small_random(rng):
    chains = []
    for _ in range(rng.int(1, 4)):
        chains.append(sorted(rng.int(0, 10) for _ in range(rng.int(1, 4))))
    return {"head": _nodes(chains)}
