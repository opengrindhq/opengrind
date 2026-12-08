"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_short(rng):
    n = rng.int(8, 12)
    return {"heights": rng.sample(range(1, 31), n)}


def random_mid(rng):
    n = rng.int(200, 300)
    return {"heights": rng.sample(range(1, 1001), n)}


def random_max(rng):
    # Every height from 1 to 100,000 used once, in random order.
    return {"heights": rng.sample(range(1, N + 1), N)}


def zigzag_max(rng):
    # Tall and short people alternate, tall ones falling and short ones rising, so a scan of the whole line is long for everyone.
    return {"heights": [N - i // 2 if i % 2 == 0 else 1 + i // 2 for i in range(N)]}


def rising_max(rng):
    return {"heights": list(range(1, N + 1))}


def falling_max(rng):
    return {"heights": list(range(N, 0, -1))}
