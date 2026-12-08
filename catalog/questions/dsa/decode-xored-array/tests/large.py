def large_all_zero(rng):
    return {"encoded": [0] * 9_999, "first": 0}


def large_random(rng):
    return {"encoded": [rng.int(0, 100_000) for _ in range(9_999)], "first": rng.int(0, 100_000)}


def large_limits(rng):
    return {"encoded": [100_000 if i % 2 == 0 else 0 for i in range(9_999)], "first": 100_000}
