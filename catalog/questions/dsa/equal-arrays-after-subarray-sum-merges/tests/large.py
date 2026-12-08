N = 100_000


def random_equal(rng):
    a = [rng.int(1, 10_000) for _ in range(N)]
    b = []
    i = 0
    while i < len(a):
        j = min(len(a), i + rng.int(1, 3))
        b.append(sum(a[i:j]))
        i = j
    return {"a": a, "b": b}


def shuffled_equal(rng):
    a = [rng.int(1, 10_000) for _ in range(N)]
    b = list(a)
    rng.shuffle(b)
    return {"a": a, "b": b}


def mismatch_large(rng):
    a = [rng.int(1, 10_000) for _ in range(N)]
    b = []
    i = 0
    while i < len(a):
        j = min(len(a), i + rng.int(1, 3))
        b.append(sum(a[i:j]))
        i = j
    b[-1] += 1
    return {"a": a, "b": b}
