# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# The expected outputs are computed by the build, never written here.

N = 100_000


def big_random(rng):
    arr = [rng.int(0, 10_000) for _ in range(N)]
    return {"arr": arr, "k": rng.int(30_000, 100_000)}


def big_k_one(rng):
    # Only one step at a time is allowed, so the only route visits every index and the answer is a plain sum.
    return {"arr": [rng.int(0, 10_000) for _ in range(N)], "k": 1}


def big_full_reach(rng):
    # Every index can jump straight to the end, so the answer is the cost of that single jump.
    return {"arr": [rng.int(0, 10_000) for _ in range(N)], "k": N}
