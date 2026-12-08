"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_garden(rng):
    # Bushes blooming on random days across the whole range, asking for a modest number of bouquets.
    return {
        "bloom_day": [rng.int(1, 10**9) for _ in range(N)],
        "m": rng.int(1000, 20000),
        "k": rng.int(2, 4),
    }


def same_day(rng):
    # Every bush blooms on the last allowed day, and every bush makes its own bouquet.
    return {"bloom_day": [10**9] * N, "m": N, "k": 1}


def rising_days(rng):
    # Bush i blooms on day i + 1, so the answer is found only at the far end of the row.
    return {"bloom_day": [i + 1 for i in range(N)], "m": 50_000, "k": 2}


def product_wraps(rng):
    # m times k is exactly 2^32, which a 32-bit product turns into 0 and so slips past the size check.
    return {"bloom_day": [rng.int(1, 10**9) for _ in range(N)], "m": 65536, "k": 65536}
