"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_chain(rng):
    # Pick a few multipliers, then make the end the value reached after a few random steps.
    arr = [rng.int(2, 10000) for _ in range(rng.int(3, 6))]
    start = rng.int(1, 99999)
    value = start
    for _ in range(rng.int(1, 3)):
        value = value * arr[rng.int(0, len(arr) - 1)] % 100000
    return {"arr": arr, "start": start, "end": value if value else 1}


def repeats_heavy(rng):
    # The maximum length, but only nine distinct numbers, so most entries repeat.
    arr = [rng.int(1, 9) for _ in range(10000)]
    return {"arr": arr, "start": rng.int(1, 99999), "end": rng.int(1, 99999)}


def even_only(rng):
    # The maximum length, all even, from an odd start: the end can never be reached.
    arr = [2 * rng.int(1, 10) for _ in range(10000)]
    return {"arr": arr, "start": 2 * rng.int(0, 49999) + 1, "end": 2 * rng.int(0, 49999) + 1}


def few_large(rng):
    # Ten large multipliers, so every product wraps around the modulus.
    arr = [rng.int(1, 10000) for _ in range(10)]
    return {"arr": arr, "start": rng.int(1, 99999), "end": rng.int(1, 99999)}
