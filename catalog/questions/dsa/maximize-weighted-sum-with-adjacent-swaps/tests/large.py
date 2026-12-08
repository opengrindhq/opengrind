N = 100_000


def random_arr(rng):
    return {"arr": [rng.int(-10_000, 10_000) for _ in range(N)]}


def descending_arr(rng):
    # Values fall by 1 every five places, from 10,000 to -9,999, so about one neighbouring pair in five is worth swapping.
    return {"arr": [10_000 - i * 20_000 // N for i in range(N)]}


def zigzag_arr(rng):
    # High values at even indices, low values at odd indices, with some noise.
    return {"arr": [10_000 - rng.int(0, 500) if i % 2 == 0 else -10_000 + rng.int(0, 500) for i in range(N)]}
