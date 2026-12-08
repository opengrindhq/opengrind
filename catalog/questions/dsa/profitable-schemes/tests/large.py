"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

CRIMES = 100


def random_plan(rng):
    # Random group sizes and profits for 100 crimes, with a random target.
    return {
        "n": 100,
        "min_profit": rng.int(0, 100),
        "group": [rng.int(1, 100) for _ in range(CRIMES)],
        "profit": [rng.int(0, 100) for _ in range(CRIMES)],
    }


def small_groups(rng):
    # Small crews and modest profits: many sets fit the members and reach the target.
    return {
        "n": 100,
        "min_profit": 50,
        "group": [rng.int(1, 3) for _ in range(CRIMES)],
        "profit": [rng.int(0, 10) for _ in range(CRIMES)],
    }


def all_subsets(rng):
    # Crimes that earn nothing, so every set of crimes is a scheme.
    return {"n": 100, "min_profit": 0, "group": [1] * CRIMES, "profit": [0] * CRIMES}
