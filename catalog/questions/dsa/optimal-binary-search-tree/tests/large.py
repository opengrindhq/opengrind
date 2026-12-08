"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200


def random_keys(rng):
    keys = []
    cur = rng.int(-1_000_000_000, -999_999_000)
    for _ in range(N):
        keys.append(cur)
        cur += rng.int(1, 5_000_000)
    return {"keys": keys, "freq": [rng.int(0, 10_000) for _ in range(N)]}


def equal_row(rng):
    # Every search count at the limit, so every key is equally heavy.
    return {"keys": [i * 3 for i in range(N)], "freq": [10_000] * N}


def skewed_row(rng):
    # Search counts rise steadily with the key, with a little noise.
    keys = [i * 7 - 700 for i in range(N)]
    freq = [i * 50 + rng.int(0, 9) for i in range(N)]
    return {"keys": keys, "freq": freq}
