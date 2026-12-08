# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 1000


def random_values(rng):
    return {"arr": [rng.int(1, 10000) for _ in range(N)], "k": rng.int(0, 40), "x": rng.int(2, 30)}


def small_values(rng):
    # Values 1 to 30 repeat a lot, so many pairs share an interval.
    return {"arr": [rng.int(1, 30) for _ in range(N)], "k": rng.int(3, 12), "x": 3}


def multiples_of_ten(rng):
    # Every element is divisible by 10, so the count is just the number of elements in each interval.
    return {"arr": [rng.int(1, 1000) * 10 for _ in range(N)], "k": rng.int(50, 200), "x": 10}


def at_limit(rng):
    # Every element at the value limit: each pair's interval holds all N elements.
    return {"arr": [10000] * N, "k": N, "x": 10000}
