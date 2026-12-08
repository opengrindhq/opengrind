"""Generators for the two large tests: the two largest allowed values of n. Each returns a fixed input,
since the range is so small that a random pick could repeat another test."""


def near_limit(rng):
    return {"n": 17}


def at_limit(rng):
    return {"n": 18}
