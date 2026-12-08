"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_case(rng):
    return {
        "initial_energy": rng.int(1, 100),
        "initial_experience": rng.int(1, 100),
        "energy": [rng.int(1, 100) for _ in range(N)],
        "experience": [rng.int(1, 100) for _ in range(N)],
    }


def heavy_case(rng):
    # Every opponent at the limit, starting from the weakest stats.
    return {"initial_energy": 1, "initial_experience": 1, "energy": [100] * N, "experience": [100] * N}


def light_case(rng):
    # Every opponent at the weakest stats, starting from the strongest.
    return {"initial_energy": 100, "initial_experience": 100, "energy": [1] * N, "experience": [1] * N}
