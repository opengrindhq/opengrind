# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.
N = 1000


def random_table(rng):
    return {"n": N, "keys": [rng.int(0, 1_000_000_000) for _ in range(N)]}


def same_key(rng):
    # One value repeated at the limit: every key wants the same home slot.
    value = rng.int(0, N - 1)
    return {"n": N, "keys": [value] * N}


def all_collide(rng):
    # Every key has home slot 0, so each insert walks a long probe chain.
    keys = [i * 1000 for i in range(N)]
    rng.shuffle(keys)
    return {"n": N, "keys": keys}


def big_values(rng):
    # Large keys with a prime table size.
    return {"n": 997, "keys": [rng.int(999_000_000, 1_000_000_000) for _ in range(N)]}
