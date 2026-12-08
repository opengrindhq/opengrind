"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 10_000


def random_rotated(rng):
    vals = [-100_000_000 + 20_000 * i + rng.int(0, 19_999) for i in range(N)]
    r = rng.int(0, N - 1)
    return {"arr": vals[r:] + vals[:r], "k": rng.int(-100_000_000, 100_000_000)}


def pair_rotated(rng):
    # k is the sum of a mirrored pair, so the answer is yes and the sum stays within the limits.
    vals = [-100_000_000 + 20_000 * i + rng.int(0, 19_999) for i in range(N)]
    i = rng.int(0, N - 1)
    k = vals[i] + vals[N - 1 - i]
    r = rng.int(0, N - 1)
    return {"arr": vals[r:] + vals[:r], "k": k}


def no_pair_rotated(rng):
    # Every value is a multiple of 3 and k leaves remainder 1, so no two values can add up to k.
    vals = [3 * (-33_333_333 + 6_666 * i + rng.int(0, 6_665)) for i in range(N)]
    r = rng.int(0, N - 1)
    k = 1 + 3 * rng.int(-33_333_333, 33_333_333)
    return {"arr": vals[r:] + vals[:r], "k": k}
