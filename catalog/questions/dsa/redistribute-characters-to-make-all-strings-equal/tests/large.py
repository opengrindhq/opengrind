"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

WORDS = 100
LENGTH = 60


def large_balanced(rng):
    # 2,000 a's, 2,500 b's and 1,500 c's: 6,000 letters in all, and each count is a multiple of 100.
    pool = ["a"] * 2000 + ["b"] * 2500 + ["c"] * 1500
    rng.shuffle(pool)
    return {"words": ["".join(pool[i * LENGTH:(i + 1) * LENGTH]) for i in range(WORDS)]}


def large_unbalanced(rng):
    # The same kind of pool, but b has 2,499 copies and one stray d: no split is possible.
    pool = ["a"] * 2000 + ["b"] * 2499 + ["c"] * 1500 + ["d"]
    rng.shuffle(pool)
    return {"words": ["".join(pool[i * LENGTH:(i + 1) * LENGTH]) for i in range(WORDS)]}


def large_full(rng):
    return {"words": ["z" * 100 for _ in range(WORDS)]}


def large_random(rng):
    return {"words": ["".join(chr(97 + rng.int(0, 25)) for _ in range(rng.int(1, 100))) for _ in range(WORDS)]}
