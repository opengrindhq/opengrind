"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

N = 100_000


def large_chain(rng):
    # A left-leaning chain of 100,000 nodes numbered 1 to N down the chain. Level order lists both child slots
    # of each node, so node i sits at index 2 * (i - 2) + 1 for i >= 2. The last node's right slot is trimmed.
    values = [1]
    for i in range(2, N + 1):
        values += [i, None]
    values = values[:-1]
    return {"root": values, "p": "root[1]", "q": f"root[{2 * N - 3}]"}


def large_complete(rng):
    # A complete tree of 100,000 distinct values, stored level by level with no gaps.
    values = rng.sample(list(range(-100_000, 100_001)), N)
    p = rng.int(0, N - 1)
    q = rng.int(0, N - 1)
    while q == p:
        q = rng.int(0, N - 1)
    return {"root": values, "p": f"root[{p}]", "q": f"root[{q}]"}
