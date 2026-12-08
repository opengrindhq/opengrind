"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200


def large_random(rng):
    return {"nums": [rng.int(1, 100) for _ in range(N)], "k": rng.int(1, 99)}


def large_cluster(rng):
    # Only ten distinct values, so any two copies of neighbouring values pair up with k = 1.
    return {"nums": [rng.int(1, 10) for _ in range(N)], "k": 1}


def large_two_values(rng):
    # 100 ones and 100 hundreds: every one pairs with every hundred, the largest answer, 10,000.
    return {"nums": [1 if i % 2 == 0 else 100 for i in range(N)], "k": 99}
