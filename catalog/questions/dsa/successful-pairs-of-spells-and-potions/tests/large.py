"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000


def _values(rng, low, high, count):
    return [rng.int(low, high) for _ in range(count)]


def random_big(rng):
    # Both lists and the target are random across their full ranges.
    return {
        "spells": _values(rng, 1, 100_000, N),
        "potions": _values(rng, 1, 100_000, N),
        "success": rng.int(1, 10_000_000_000),
    }


def ascending_potions(rng):
    # Every spell is the weakest possible, and the potions climb to the top, so each spell needs one potion.
    return {
        "spells": [1] * N,
        "potions": list(range(1, N + 1)),
        "success": N,
    }


def mostly_none(rng):
    # Potions are weak, so no product reaches the target: every count is 0.
    return {
        "spells": _values(rng, 1, 100_000, N),
        "potions": _values(rng, 1, 10, N),
        "success": 10_000_000_000,
    }
