"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_graph(rng):
    n = 100_000
    channels = []
    for _ in range(200_000):
        a = rng.int(0, n - 1)
        b = (a + rng.int(1, n - 1)) % n
        channels.append([a, b, rng.int(0, 1_000_000_000)])
    return {"n": n, "channels": channels, "source": 0, "dest": n - 1}


def long_chain(rng):
    n = 100_000
    channels = [[i, i + 1, rng.int(0, 1_000_000_000)] for i in range(n - 1)]
    rng.shuffle(channels)
    return {"n": n, "channels": channels, "source": 0, "dest": n - 1}


def star_limit(rng):
    # Every channel opens at the limit, so the answer is the limit itself.
    n = 100_000
    channels = [[0, i, 1_000_000_000] for i in range(1, n)]
    return {"n": n, "channels": channels, "source": 1, "dest": n - 1}
