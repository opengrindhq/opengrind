def large_random(rng):
    return {"a": rng.int(0, 1000000000), "b": rng.int(0, 1000000000), "c": rng.int(0, 1000000000)}


def large_close(rng):
    return {"a": rng.int(400000000, 600000000), "b": rng.int(400000000, 600000000), "c": rng.int(0, 1000000000)}


def large_max_c(rng):
    return {"a": rng.int(0, 1000), "b": rng.int(0, 1000), "c": 1000000000}
