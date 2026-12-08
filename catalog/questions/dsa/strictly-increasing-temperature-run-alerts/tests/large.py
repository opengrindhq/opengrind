N = 100_000


def random_run(rng):
    return {"temps": [rng.int(-10000, 10000) for _ in range(N)]}


def rising_runs(rng):
    # Short rising stretches joined end to end, so alerts come in clusters.
    temps = []
    while len(temps) < N:
        length = rng.int(1, 12)
        start = rng.int(-10000, 9988)
        for k in range(length):
            temps.append(start + k)
    return {"temps": temps[:N]}


def limit_zigzag(rng):
    # Readings swing between the two limits, so no five readings ever rise.
    return {"temps": [10000 if i % 2 else -10000 for i in range(N)]}
