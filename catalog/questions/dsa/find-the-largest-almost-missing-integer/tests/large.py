"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def wide_window(rng):
    # One window covering the whole list of 50 numbers, so every value counts once and the answer is the largest value present.
    return {"nums": [rng.int(0, 50) for _ in range(50)], "k": 50}


def short_window(rng):
    # Windows of length 1: each number's tally is how often it appears in the list.
    return {"nums": [rng.int(0, 50) for _ in range(50)], "k": 1}


def crowded_values(rng):
    # Only four values in play, so most numbers sit in many windows and the answer is often -1.
    return {"nums": [rng.int(0, 3) for _ in range(50)], "k": rng.int(10, 40)}
