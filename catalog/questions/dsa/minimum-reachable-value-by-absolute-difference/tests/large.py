def random_pair(rng):
    return {"a": rng.int(0, 1_000_000_000), "b": rng.int(1, 1_000_000_000)}


def near_limits(rng):
    # The remainder is almost B, so its partner is 1.
    return {"a": 999_999_998, "b": 999_999_999}


def negative_large(rng):
    return {"a": rng.int(0, 1_000_000_000), "b": rng.int(-1_000_000_000, -1)}
