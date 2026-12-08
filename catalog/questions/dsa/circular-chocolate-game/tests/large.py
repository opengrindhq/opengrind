# Generators for the large tests. Each takes the harness rng and returns the arguments by name.
N = 100_000


def random_stacks(rng):
    return {"stacks": [rng.int(0, 10_000) for _ in range(N)]}


def full_stacks(rng):
    # Every stack at the limit, so the game lasts about a billion turns.
    return {"stacks": [10_000] * N}


def last_minimum(rng):
    # Only the last stack has a single chocolate, so the loser is decided at the very end of the first laps.
    return {"stacks": [10_000] * (N - 1) + [1]}
