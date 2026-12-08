"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The inputs are fixed: the largest n allowed, with one gap k each. Expected outputs are computed by the build."""


def nine_digits_gap_one(rng):
    return {"n": 9, "k": 1}


def nine_digits_gap_three(rng):
    return {"n": 9, "k": 3}


def nine_digits_gap_six(rng):
    return {"n": 9, "k": 6}
