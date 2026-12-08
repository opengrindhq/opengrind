"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

N = 100_000


def random_monsters(rng):
    # Random distances and speeds, all at the limits in size.
    return {
        "dist": [rng.int(1, 100_000) for _ in range(N)],
        "speed": [rng.int(1, 100_000) for _ in range(N)],
    }


def full_row(rng):
    # Every monster is 100,000 km away at 1 km per minute, so none reaches the city before the last shot.
    return {"dist": [100_000] * N, "speed": [1] * N}


def steady_march(rng):
    # Monster i is i + 1 km away at 1 km per minute, so they arrive one each minute, in the order listed.
    return {"dist": [i + 1 for i in range(N)], "speed": [1] * N}
