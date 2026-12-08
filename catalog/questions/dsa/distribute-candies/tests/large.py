"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000
LOW = -100_000
HIGH = 100_000


def random_types(rng):
    # Ten thousand candies drawn from a pool of 1,500 random types.
    pool = rng.sample(list(range(LOW, HIGH + 1)), 1500)
    return {"candy_type": [pool[rng.int(0, 1499)] for _ in range(N)]}


def all_different(rng):
    # Ten thousand different types, so the answer is capped at half the candies.
    return {"candy_type": rng.sample(list(range(LOW, HIGH + 1)), N)}


def few_types(rng):
    # Three types only, each many times over, in a shuffled order.
    pool = rng.sample(list(range(LOW, HIGH + 1)), 3)
    candies = [pool[i % 3] for i in range(N)]
    rng.shuffle(candies)
    return {"candy_type": candies}
