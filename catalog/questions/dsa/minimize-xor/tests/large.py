def large_random_1(rng):
    return {"num1": rng.int(1, 1_000_000_000), "num2": rng.int(1, 1_000_000_000)}


def large_random_2(rng):
    return {"num1": rng.int(500_000_000, 1_000_000_000), "num2": rng.int(1, 1_000_000_000)}
