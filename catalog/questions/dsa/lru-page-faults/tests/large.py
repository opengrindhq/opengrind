N = 100_000


def random_pages(rng):
    return {"pages": [rng.int(0, 1_000_000_000) for _ in range(N)], "capacity": rng.int(1, 10_000)}


def cycle_pages(rng):
    # 10,001 distinct pages cycled through 10,000 frames: LRU misses on every request.
    return {"pages": [i % 10_001 for i in range(N)], "capacity": 10_000}


def few_pages(rng):
    # Only 50 distinct pages with room for all of them: faults equal the distinct count.
    return {"pages": [rng.int(1, 50) for _ in range(N)], "capacity": 10_000}
