N = 100_000


def random_pairs(rng):
    return {"pairs": [[rng.int(0, 10_000), rng.int(0, 10_000)] for _ in range(N)]}


def same_total(rng):
    blues = [rng.int(0, 10_000) for _ in range(N)]
    return {"pairs": [[b, 10_000 - b] for b in blues]}


def max_values(rng):
    return {"pairs": [[10_000, 10_000] for _ in range(N)]}
