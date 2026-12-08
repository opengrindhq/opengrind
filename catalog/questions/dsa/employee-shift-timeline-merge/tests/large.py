"""Generators for the random and large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def _name(rng):
    length = rng.int(1, 8)
    return "".join(chr(97 + rng.int(0, 25)) for _ in range(length))


def small_random(rng):
    n = rng.int(1, 8)
    names = [_name(rng) for _ in range(n)]
    starts = [rng.int(0, 20) for _ in range(n)]
    ends = [s + rng.int(1, 8) for s in starts]
    return {"names": names, "starts": starts, "ends": ends}


def large_random(rng):
    names = [_name(rng) for _ in range(N)]
    starts = [rng.int(0, 999_000_000) for _ in range(N)]
    ends = [s + rng.int(1, 1000) for s in starts]
    return {"names": names, "starts": starts, "ends": ends}


def large_spread(rng):
    # Each shift starts 10,000 after the one before and lasts 5,000, so nothing overlaps.
    names = [_name(rng) for _ in range(N)]
    starts = [i * 10_000 for i in range(N)]
    ends = [s + 5_000 for s in starts]
    return {"names": names, "starts": starts, "ends": ends}


def large_full(rng):
    # Every shift covers the whole range up to the limit, so the answer is one long segment.
    names = [_name(rng) for _ in range(N)]
    return {"names": names, "starts": [0] * N, "ends": [1_000_000_000] * N}
