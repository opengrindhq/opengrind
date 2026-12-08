"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_stacks(rng):
    # Five hundred stacks of four coins at random: 2,000 coins in all, and 1,000 of them taken.
    piles = [[rng.int(1, 100000) for _ in range(4)] for _ in range(500)]
    return {"piles": piles, "k": 1000}


def two_tall_stacks(rng):
    # Two stacks of a thousand coins each: the best choice takes coins from the top of both.
    piles = [[rng.int(1, 100000) for _ in range(1000)] for _ in range(2)]
    return {"piles": piles, "k": 1000}


def all_max_stacks(rng):
    # A thousand stacks of two coins, every coin worth the largest value allowed.
    return {"piles": [[100000, 100000] for _ in range(1000)], "k": 1000}
