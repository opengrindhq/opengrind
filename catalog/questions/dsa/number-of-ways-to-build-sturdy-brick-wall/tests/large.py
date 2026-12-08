def full_mix(rng):
    return {"height": 100, "width": 8, "bricks": [1, 2, 3, 4, 5, 6, 7, 8]}


def random_mix(rng):
    bricks = [1, 2, 3, 4, 5, 6, 7, 8]
    rng.shuffle(bricks)
    return {"height": 100, "width": 8, "bricks": bricks[: rng.int(3, 8)]}


def two_bricks(rng):
    small = rng.int(1, 4)
    large = rng.int(small + 1, 8)
    return {"height": 100, "width": 8, "bricks": [small, large]}
