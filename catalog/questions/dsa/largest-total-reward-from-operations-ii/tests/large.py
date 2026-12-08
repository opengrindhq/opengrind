"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 50_000


def random_rewards(rng):
    return {"reward_values": [rng.int(1, N) for _ in range(N)]}


def distinct_rewards(rng):
    # Every value once, shuffled: the most different rewards the limits allow.
    values = list(range(1, N + 1))
    rng.shuffle(values)
    return {"reward_values": values}


def few_values(rng):
    # Thousands of copies of a few small values: lots of repeats, and the totals stay small.
    return {"reward_values": [rng.int(1, 60) for _ in range(N)]}
