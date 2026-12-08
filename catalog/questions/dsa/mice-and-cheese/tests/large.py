"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_rewards(rng):
    n = 100000
    reward1 = [rng.int(1, 1000) for _ in range(n)]
    reward2 = [rng.int(1, 1000) for _ in range(n)]
    return {"reward1": reward1, "reward2": reward2, "k": rng.int(0, n)}


def all_equal_big(rng):
    # Every reward is the same, so many different splits give the same total.
    n = 100000
    return {"reward1": [1000] * n, "reward2": [1000] * n, "k": 50000}


def extreme_pattern(rng):
    # The first mouse gains a lot on odd cheeses and loses a lot on even ones.
    n = 100000
    reward1 = [1000 if i % 2 else 1 for i in range(n)]
    reward2 = [1 if i % 2 else 1000 for i in range(n)]
    return {"reward1": reward1, "reward2": reward2, "k": 60000}
