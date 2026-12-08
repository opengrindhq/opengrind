"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100000


def small_random(rng):
    n = rng.int(3, 8)
    flowers = [rng.int(1, 20) for _ in range(n)]
    return {
        "flowers": flowers,
        "new_flowers": rng.int(1, 60),
        "target": rng.int(1, 30),
        "full": rng.int(1, 20),
        "partial": rng.int(1, 20),
    }


def max_random(rng):
    flowers = [rng.int(1, 100000) for _ in range(N)]
    return {
        "flowers": flowers,
        "new_flowers": rng.int(1, 10**10),
        "target": rng.int(1, 100000),
        "full": rng.int(1, 100000),
        "partial": rng.int(1, 100000),
    }


def max_equal(rng):
    # Every garden starts with one flower and the budget is as large as allowed.
    return {"flowers": [1] * N, "new_flowers": 10**10, "target": 100000, "full": 100000, "partial": 100000}


def max_spread(rng):
    # The starting counts climb from 1 to 100,000, so the best split sits somewhere in the middle.
    flowers = [i % 100000 + 1 for i in range(N)]
    return {"flowers": flowers, "new_flowers": 10**10, "target": 100000, "full": 100000, "partial": 100000}
