"""Generators for the long tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The answers are long lists, so these are built at release and stored as fingerprints."""


def size_9(rng):
    return {"n": 9}


def size_10(rng):
    return {"n": 10}


def size_11(rng):
    return {"n": 11}


def size_12(rng):
    return {"n": 12}


def size_13(rng):
    return {"n": 13}


def size_14(rng):
    return {"n": 14}
