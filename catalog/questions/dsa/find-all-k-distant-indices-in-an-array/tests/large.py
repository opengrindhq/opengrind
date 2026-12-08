"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 1000


def big_random(rng):
    nums = [rng.int(1, 1000) for _ in range(N)]
    return {"nums": nums, "key": nums[rng.int(0, N - 1)], "k": rng.int(1, 50)}


def big_sparse(rng):
    # The key 1000 appears once, far from both ends, and no other value reaches 1000.
    nums = [rng.int(1, 999) for _ in range(N)]
    nums[rng.int(100, 900)] = 1000
    return {"nums": nums, "key": 1000, "k": 3}


def big_dense(rng):
    # Every position holds the key and k is at its limit, so every index counts.
    return {"nums": [1000] * N, "key": 1000, "k": N}
