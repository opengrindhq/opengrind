# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100


def large_random(rng):
    return {"arr": [rng.int(1, 3) for _ in range(N)]}


def large_distinct(rng):
    return {"arr": rng.sample(list(range(1, 10001)), N)}


def large_mirror(rng):
    half = [rng.int(1, 10000) for _ in range(N // 2)]
    return {"arr": half + half[::-1]}
