# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 100000


def random_arr(rng):
    # Every value twice, shuffled, so arrivals and departures interleave at random.
    items = [v for v in range(1, N + 1) for _ in range(2)]
    rng.shuffle(items)
    return {"arr": items, "k": rng.int(1, 50000)}


def rising_arr(rng):
    # Every value arrives first, then all leave in the same order: half the arrivals are turned away.
    return {"arr": list(range(1, N + 1)) + list(range(1, N + 1)), "k": 50000}


def full_arr(rng):
    # One computer; each value arrives in order, then leaves in reverse.
    return {"arr": list(range(1, N + 1)) + list(range(N, 0, -1)), "k": 1}
