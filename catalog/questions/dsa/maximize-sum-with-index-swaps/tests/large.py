N = 5000


# Random values across the full range, so every index is different.
def random_pair(rng):
    return {"arr1": [rng.int(1, 1000000) for _ in range(N)], "arr2": [rng.int(1, 1000000) for _ in range(N)]}


# Each index pairs the largest value with the smallest, and the side alternates.
def alternating_extremes(rng):
    return {"arr1": [1000000 if i % 2 == 0 else 1 for i in range(N)], "arr2": [1 if i % 2 == 0 else 1000000 for i in range(N)]}


# One row climbs while the other falls, so the best swaps are spread along the whole row.
def rising_falling(rng):
    return {"arr1": [1 + i * 200 for i in range(N)], "arr2": [1000000 - i * 200 for i in range(N)]}
