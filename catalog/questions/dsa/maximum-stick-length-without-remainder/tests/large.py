N = 5000


def random_sticks(rng):
    return {"lengths": [rng.int(1, 1000000) for _ in range(N)]}


def shared_sticks(rng):
    g = rng.int(2, 1000)
    return {"lengths": [g * rng.int(1, 1000000 // g) for _ in range(N)]}


def near_max(rng):
    return {"lengths": [1000000] * (N - 1) + [999999]}
