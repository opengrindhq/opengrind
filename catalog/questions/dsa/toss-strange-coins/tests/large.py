"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
The expected outputs are computed by the build, never written here."""

N = 1000


def random_coins(rng):
    return {"prob": [rng.int(0, 100) / 100 for _ in range(N)], "target": rng.int(0, N)}


def half_coins(rng):
    # Every coin is fair, so the answer is a binomial spread over all counts.
    return {"prob": [0.5] * N, "target": 500}


def mixed_coins(rng):
    # Certain heads, certain tails and fractional coins, shuffled together.
    prob = [0.0] * 400 + [1.0] * 400 + [0.37] * 200
    rng.shuffle(prob)
    return {"prob": prob, "target": 600}
