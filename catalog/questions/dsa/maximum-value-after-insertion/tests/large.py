"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_digits(rng):
    return {"n": "".join(str(rng.int(1, 9)) for _ in range(N)), "x": rng.int(1, 9)}


def random_negative_digits(rng):
    return {"n": "-" + "".join(str(rng.int(1, 9)) for _ in range(N - 1)), "x": rng.int(1, 9)}


def ascending_digits(rng):
    # Digits rise from 1 to 9 along the string, so the spot for the new digit is near the middle.
    return {"n": "".join(str(1 + i * 9 // N) for i in range(N)), "x": 5}
