"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The answers are long, so the largest sizes stay below the point where a stored answer gets too big."""


def twelve_bits(rng):
    return {"n": 12}


def thirteen_bits(rng):
    return {"n": 13}


def fourteen_bits(rng):
    return {"n": 14}


def fifteen_bits(rng):
    # 32,768 values: the largest size whose stored answer fits the size limit.
    return {"n": 15}
