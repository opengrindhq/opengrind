"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 4000


def medium_random(rng):
    # A random permutation of 1 to 40.
    p = list(range(1, 41))
    rng.shuffle(p)
    return {"nums": p}


def random_permutation(rng):
    p = list(range(1, N + 1))
    rng.shuffle(p)
    return {"nums": p}


def falling(rng):
    return {"nums": list(range(N, 0, -1))}


def interleaved(rng):
    # Pairs of a high value and a low value in turn, so most positions have bigger values on one side.
    half = N // 2
    p = []
    for t in range(half):
        p.append(half + t + 1)
        p.append(t + 1)
    return {"nums": p}
