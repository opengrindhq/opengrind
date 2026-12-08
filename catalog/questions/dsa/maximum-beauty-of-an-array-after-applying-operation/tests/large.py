def large_equal(rng):
    n = 100_000
    val = rng.int(1, 100_000)
    return {"nums": [val] * n, "k": rng.int(0, 100_000)}


def large_random(rng):
    n = 100_000
    return {"nums": [rng.int(0, 100_000) for _ in range(n)], "k": rng.int(100, 5000)}
