"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Trees are given level by level, with None for a missing child. Expected outputs are computed by the build."""

N = 1000


def random_tree(rng):
    # 1000 nodes filled level by level, each value 0 or 1 at random.
    return {"root": [rng.int(0, 1) for _ in range(N)]}


def ones_tree(rng):
    # 1000 nodes, every value 1.
    return {"root": [1] * N}


def random_skew(rng):
    # Up to 1000 nodes in a 10-level array. Each child exists with 90% chance, so the shape is ragged.
    size = 1023
    present = [False] * size
    values = [0] * size
    present[0] = True
    values[0] = rng.int(0, 1)
    count = 1
    for i in range(size):
        if not present[i]:
            continue
        for c in (2 * i + 1, 2 * i + 2):
            if c < size and count < N and rng.int(1, 100) <= 90:
                present[c] = True
                values[c] = rng.int(0, 1)
                count += 1
    last = max(i for i in range(size) if present[i])
    return {"root": [values[i] if present[i] else None for i in range(last + 1)]}
