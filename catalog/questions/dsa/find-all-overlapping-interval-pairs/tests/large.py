N = 2000


def sparse_row(rng):
    out = []
    for _ in range(N):
        s = rng.int(0, 999_999_000)
        out.append([s, s + rng.int(1, 1000)])
    return {"intervals": out}


def dense_row(rng):
    out = []
    for _ in range(N):
        s = rng.int(0, 10_000)
        out.append([s, s + rng.int(1, 10_000)])
    return {"intervals": out}


def long_chain(rng):
    # Each interval overlaps only the next one, and the list is shuffled.
    out = [[5 * i, 5 * i + 7] for i in range(N)]
    rng.shuffle(out)
    return {"intervals": out}
