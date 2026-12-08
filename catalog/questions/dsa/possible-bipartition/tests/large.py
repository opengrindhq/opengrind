"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 2000
PAIRS = 10000


def chain(rng):
    # Person 1 dislikes 2, 2 dislikes 3, and so on: one long line of 1,999 dislikes.
    return {"n": N, "dislikes": [[i, i + 1] for i in range(1, N)]}


def random_pairs(rng):
    # Random dislikes between any two people, each pair listed once.
    seen = set()
    while len(seen) < PAIRS:
        a, b = rng.int(1, N), rng.int(1, N)
        if a != b:
            seen.add((min(a, b), max(a, b)))
    return {"n": N, "dislikes": [[a, b] for a, b in sorted(seen)]}


def split_pairs(rng):
    # Every dislike joins the first half of the people to the second half, so two groups always work.
    seen = set()
    while len(seen) < PAIRS:
        seen.add((rng.int(1, N // 2), rng.int(N // 2 + 1, N)))
    return {"n": N, "dislikes": [[a, b] for a, b in sorted(seen)]}
