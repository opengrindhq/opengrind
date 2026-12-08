N = 100_000


def large_random(rng):
    return {"points": [[rng.int(0, 1_000_000_000), rng.int(0, 1_000_000_000)] for _ in range(N)]}


def large_uniform(rng):
    pts = [[i * 10_000, rng.int(0, 1_000_000_000)] for i in range(N)]
    rng.shuffle(pts)
    return {"points": pts}
