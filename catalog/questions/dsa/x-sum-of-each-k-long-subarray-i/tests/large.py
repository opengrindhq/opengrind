"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

# Length 50, values up to 50, as the statement allows.


def random_windows(rng):
    return {"nums": [rng.int(1, 50) for _ in range(50)], "k": 20, "x": 4}


def two_values(rng):
    # Only the values 1 to 3 appear, so counts tie again and again and the tie rule does the work.
    return {"nums": [rng.int(1, 3) for _ in range(50)], "k": 17, "x": 2}


def big_window(rng):
    # One window holds the whole list, and every value is the largest allowed.
    return {"nums": [50] * 50, "k": 50, "x": 50}
