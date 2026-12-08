"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_ones(rng):
    # A random multiple of three ones, each at a random position.
    m = rng.int(1, 30_000)
    spots = rng.sample(range(N), 3 * m)
    chars = ["0"] * N
    for p in spots:
        chars[p] = "1"
    return {"s": "".join(chars)}


def big_product(rng):
    # Three ones with long runs of zeros between them. The answer is the product of the two gaps, which
    # passes the modulus, so the result must be reduced.
    a = rng.int(30_000, 45_000)
    b = rng.int(30_000, 45_000)
    chars = ["0"] * N
    chars[0] = "1"
    chars[a] = "1"
    chars[a + b] = "1"
    return {"s": "".join(chars)}


def all_zeros(rng):
    return {"s": "0" * N}
