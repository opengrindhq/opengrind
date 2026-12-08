N = 100_000


def random_set(rng):
    seen = set()
    while len(seen) < N:
        seen.add(rng.int(1, 10 ** 9))
    values = list(seen)
    rng.shuffle(values)
    return {"values": values}


def scaled_set(rng):
    ks = set()
    while len(ks) < N:
        ks.add(rng.int(1, 142_857_142))
    values = [7 * k for k in ks]
    rng.shuffle(values)
    return {"values": values}


def spaced_set(rng):
    values = [1 + 10_000 * i for i in range(N)]
    rng.shuffle(values)
    return {"values": values}
