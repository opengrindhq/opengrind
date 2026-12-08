"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def heavy_pair(rng):
    # Both piles near the limit, with an uneven split so the two starting colors give different heights.
    return {"red": 97, "blue": 83}


def random_pair(rng):
    # Two random piles in the upper part of the range.
    return {"red": rng.int(60, 100), "blue": rng.int(60, 100)}
