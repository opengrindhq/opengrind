# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_brackets(rng):
    return {"s": "".join("{" if rng.int(0, 1) == 0 else "}" for _ in range(N))}


def all_open(rng):
    return {"s": "{" * N}


def open_then_close(rng):
    # Closers first, then openers: the leftovers are one long run of each kind.
    return {"s": "}" * (N // 2) + "{" * (N // 2)}
