N = 100_000


def random_arrays(rng):
    g = [rng.int(0, 1_000_000_000) for _ in range(N)]
    s = [rng.int(0, 1_000_000_000) for _ in range(N)]
    return {"g": g, "s": s}


def top_values(rng):
    g = [rng.int(999_000_000, 1_000_000_000) for _ in range(N)]
    s = [rng.int(999_000_000, 1_000_000_000) for _ in range(N)]
    return {"g": g, "s": s}


def dense_small(rng):
    g = [rng.int(0, 20) for _ in range(N)]
    s = [rng.int(0, 20) for _ in range(N)]
    return {"g": g, "s": s}
