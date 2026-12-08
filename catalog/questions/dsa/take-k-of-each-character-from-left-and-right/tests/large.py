"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def max_size_random(rng):
    s = "".join("abc"[rng.int(0, 2)] for _ in range(N))
    return {"s": s, "k": 8000}


def max_size_periodic(rng):
    s = "abc" * (N // 3) + "a"
    return {"s": s, "k": 30000}


def max_size_skewed(rng):
    # Mostly a's, with only 600 b's and 400 c's, so one letter runs out first.
    chars = ["a"] * 99_000 + ["b"] * 600 + ["c"] * 400
    rng.shuffle(chars)
    return {"s": "".join(chars), "k": 400}
