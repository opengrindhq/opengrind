"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_piles(rng):
    return {"candies": [rng.int(1, 10_000_000) for _ in range(N)], "k": rng.int(1, 1_000_000_000)}


def huge_k(rng):
    # Piles close to the largest size, and k close to the whole amount of candy, so the answer is 0, 1 or 2.
    return {"candies": [rng.int(9_000_000, 10_000_000) for _ in range(N)], "k": rng.int(500_000_000_000, 1_000_000_000_000)}


def overflow_total(rng):
    # Big piles and a k near 3 * 10^11: the answer is a few candies, and the share count at tiny sizes passes 2^31.
    return {"candies": [rng.int(9_000_000, 10_000_000) for _ in range(N)], "k": rng.int(250_000_000_000, 350_000_000_000)}


def small_k_many(rng):
    return {"candies": [rng.int(1, 10_000_000) for _ in range(N)], "k": rng.int(1, 100_000)}
