"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def big_power_six(rng):
    # C only has factors 2 and 3, and M is 1 modulo 6, so C and M are coprime and C divides 6 to the power B.
    return {"a": 6, "b": rng.int(900_000_000, 1_000_000_000), "c": 2 ** rng.int(0, 15) * 3 ** rng.int(0, 9), "m": 6 * rng.int(1, 166_666_666) + 1}


def big_power_ten(rng):
    # C only has factors 2 and 5, and M is 1 modulo 10, so C and M are coprime and C divides 10 to the power B.
    return {"a": 10, "b": rng.int(900_000_000, 1_000_000_000), "c": 2 ** rng.int(0, 11) * 5 ** rng.int(0, 8), "m": 10 * rng.int(1, 99_999_999) + 1}


def big_free_base(rng):
    # C is 1, so the division is trivial and the exponent is the only hard part.
    return {"a": rng.int(2, 1_000_000_000), "b": rng.int(900_000_000, 1_000_000_000), "c": 1, "m": rng.int(2, 1_000_000_000)}
