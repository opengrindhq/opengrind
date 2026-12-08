"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def balanced_full(rng):
    # A complete tree of the largest size: every level full except the last, which fills from the left.
    return {"root": [rng.int(-100, 100) for _ in range(N)]}


def random_shape(rng):
    # Each node gets two child slots, each filled with probability 0.7, until the size limit is reached.
    limit = N
    out = [rng.int(-100, 100)]
    count = 1
    p = 0
    while p < len(out) and count < limit:
        if out[p] is not None:
            for _ in range(2):
                if count < limit and rng.int(1, 10) <= 7:
                    out.append(rng.int(-100, 100))
                    count += 1
                else:
                    out.append(None)
        p += 1
    while out and out[-1] is None:
        out.pop()
    return {"root": out}
