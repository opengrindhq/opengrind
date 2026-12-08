"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name. Lists have 200,000 nodes, the largest size the test builder allows. Expected outputs are computed by the build."""

N = 200_000


def random_list(rng):
    values = []
    for _ in range(N):
        v = rng.int(-10**9, 10**9)
        values.append(0 if v == -1 else v)
    return {"head": values}


def ascending_list(rng):
    return {"head": [i * 5 - 500_000 for i in range(N)]}


def max_value_list(rng):
    return {"head": [10**9] * N}
