"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_costs(rng):
    return {"costs": [[rng.int(1, 1000), rng.int(1, 1000)] for _ in range(100)]}


def skewed_costs(rng):
    # Fifty candidates are cheaper in city A and fifty are cheaper in city B, in shuffled order.
    people = [[rng.int(1, 200), rng.int(800, 1000)] for _ in range(50)]
    people += [[rng.int(800, 1000), rng.int(1, 200)] for _ in range(50)]
    rng.shuffle(people)
    return {"costs": people}


def limit_costs(rng):
    # Every fare at the top of the range; the answer is 100 × 1000.
    return {"costs": [[1000, 1000] for _ in range(100)]}
