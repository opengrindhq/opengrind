"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def large_random(rng):
    return {
        "player1": [rng.int(0, 10) for _ in range(1000)],
        "player2": [rng.int(0, 10) for _ in range(1000)],
    }


def large_strikes(rng):
    return {
        "player1": [rng.int(7, 10) for _ in range(1000)],
        "player2": [rng.int(0, 10) for _ in range(1000)],
    }
