"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

N = 100_000


def random_members(rng):
    favorite = []
    for i in range(N):
        f = rng.int(0, N - 2)
        favorite.append(f + 1 if f >= i else f)
    return {"favorite": favorite}


def long_tail(rng):
    # Members 0 and 1 like each other. Member 2 likes 1, and every later member likes the one before it,
    # so one long line of fans leads into the pair.
    favorite = [1, 0, 1]
    for k in range(3, N):
        favorite.append(k - 1)
    return {"favorite": favorite}


def many_pairs(rng):
    half = rng.int(1000, 40000)
    pairs = 2 * half
    favorite = [i ^ 1 for i in range(pairs)]
    for _ in range(N - pairs):
        favorite.append(rng.int(0, pairs - 1))
    return {"favorite": favorite}
