N = 100_000


def large_random(rng):
    hens = [rng.int(0, 1_000_000_000) for _ in range(N)]
    grains = [rng.int(0, 1_000_000_000) for _ in range(N)]
    return {"hens": hens, "grains": grains}


def medium_random(rng):
    hens = [rng.int(0, 1000) for _ in range(30)]
    grains = [rng.int(0, 1000) for _ in range(40)]
    return {"hens": hens, "grains": grains}


def large_one_hen(rng):
    # One hen against the longest possible list of grains.
    hens = [rng.int(0, 1_000_000_000)]
    grains = [rng.int(0, 1_000_000_000) for _ in range(N)]
    return {"hens": hens, "grains": grains}


def large_same_grain(rng):
    # Every grain at the largest position: the answer is the distance from the best hen.
    hens = [rng.int(0, 1_000_000_000) for _ in range(N)]
    return {"hens": hens, "grains": [1_000_000_000] * N}
