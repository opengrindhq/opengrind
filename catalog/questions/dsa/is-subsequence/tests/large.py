"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 10_000
M = 100
LET = "abcdefghijklmnopqrstuvwxyz"


def _word(rng, n):
    return "".join(LET[rng.int(0, len(LET) - 1)] for _ in range(n))


def _pick(rng, t, k):
    # k letters of t, kept in their order, spelled as a string.
    spots = sorted(rng.sample(list(range(len(t))), k))
    return "".join(t[i] for i in spots)


def fits_long(rng):
    t = _word(rng, N)
    return {"s": _pick(rng, t, M), "t": t}


def random_long(rng):
    return {"s": _word(rng, M), "t": _word(rng, N)}


def tail_fits(rng):
    # The only b sits at the very end of a long run of a's.
    return {"s": "a" * (M - 1) + "b", "t": "a" * (N - 1) + "b"}


def tail_misses(rng):
    # The b must come first, but in t it is last.
    return {"s": "b" + "a" * (M - 1), "t": "a" * (N - 1) + "b"}


def all_same(rng):
    return {"s": "a" * M, "t": "a" * N}


def small_pair(rng):
    t = _word(rng, rng.int(0, 30))
    if rng.int(0, 1) and t:
        return {"s": _pick(rng, t, rng.int(0, len(t))), "t": t}
    return {"s": _word(rng, rng.int(0, 8)), "t": t}
