"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_pair(rng):
    a = str(rng.int(1, 9)) + "".join(str(rng.int(0, 9)) for _ in range(9999))
    b = str(rng.int(1, 9)) + "".join(str(rng.int(0, 9)) for _ in range(9999))
    return {"num1": a, "num2": b}


def nines_and_one(rng):
    return {"num1": "9" * 10000, "num2": "1"}
