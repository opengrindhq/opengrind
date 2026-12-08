"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_receivers(rng):
    return {"receiver": [rng.int(0, N - 1) for _ in range(N)], "k": rng.int(10 ** 9, 10 ** 10)}


def long_chain(rng):
    # Every player passes to the next one, and the last player passes to himself: one long tail.
    receiver = [i + 1 for i in range(N - 1)] + [N - 1]
    return {"receiver": receiver, "k": 10 ** 10}


def one_big_cycle(rng):
    # All players in one loop, in a shuffled order, so the cycle has no short shortcut.
    order = list(range(N))
    rng.shuffle(order)
    receiver = [0] * N
    for i in range(N):
        receiver[order[i]] = order[(i + 1) % N]
    return {"receiver": receiver, "k": 10 ** 10 - 3}
