def gen_large_all_even(rng):
    return {"position": [rng.int(1, 500000000) * 2 for _ in range(100)]}


def gen_large_random(rng):
    return {"position": [rng.int(1, 1000000000) for _ in range(100)]}


def gen_large_half_half(rng):
    evens = [rng.int(1, 500000000) * 2 for _ in range(50)]
    odds = [rng.int(1, 500000000) * 2 - 1 for _ in range(50)]
    pos = evens + odds
    rng.shuffle(pos)
    return {"position": pos}
