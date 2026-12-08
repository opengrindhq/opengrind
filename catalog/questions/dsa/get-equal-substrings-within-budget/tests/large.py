"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_letters(rng, n):
    return "".join(LETTERS[rng.int(0, 25)] for _ in range(n))


def random_pair(rng):
    return {"s": random_letters(rng, N), "t": random_letters(rng, N), "max_cost": rng.int(0, 1_000_000)}


def all_far(rng):
    # Every letter costs 25 to change, and the budget is at its limit.
    return {"s": "a" * N, "t": "z" * N, "max_cost": 1_000_000}


def near_equal(rng):
    # Start from the same letters and change a few of them, so most positions cost nothing.
    s = list(random_letters(rng, N))
    t = list(s)
    for _ in range(50):
        t[rng.int(0, N - 1)] = LETTERS[rng.int(0, 25)]
    return {"s": "".join(s), "t": "".join(t), "max_cost": rng.int(0, 60)}
