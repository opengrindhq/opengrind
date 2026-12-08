"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_pairs(rng):
    source = [rng.int(1, 10**5) for _ in range(N)]
    target = [rng.int(1, 10**5) for _ in range(N)]
    swaps = []
    for _ in range(N):
        a = rng.int(0, N - 1)
        b = rng.int(0, N - 2)
        if b >= a:
            b += 1
        swaps.append([a, b])
    return {"source": source, "target": target, "allowed_swaps": swaps}


def chain_shuffled(rng):
    # One chain of swaps joins every position, so the target only needs to be a rearrangement of source.
    source = [rng.int(1, 10**5) for _ in range(N)]
    target = list(source)
    rng.shuffle(target)
    swaps = [[i, i + 1] for i in range(N - 1)]
    return {"source": source, "target": target, "allowed_swaps": swaps}


def no_swaps(rng):
    source = [rng.int(1, 10**5) for _ in range(N)]
    target = [rng.int(1, 10**5) for _ in range(N)]
    return {"source": source, "target": target, "allowed_swaps": []}
