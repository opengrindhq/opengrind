N = 100_000


def random_values(rng):
    return {"nums": [rng.int(0, 1000) for _ in range(N)]}


def distinct_values(rng):
    values = [i * 10_000 for i in range(N)]
    rng.shuffle(values)
    return {"nums": values}


def paired_values(rng):
    base = [i * 7 for i in range(49_999)]
    values = base + base + [999_999_999]
    rng.shuffle(values)
    return {"nums": values}
