# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def random_chunks(rng):
    return {"arr": [rng.int(1, 10000) for _ in range(50000)], "k": rng.int(0, 49999)}


def rising_chunks(rng):
    # Sweetness rises steadily from 1 to 10000, with a small k, so the answer is a large sum.
    return {"arr": [i * 10000 // 50000 + 1 for i in range(50000)], "k": rng.int(1, 300)}


def ones_max_cuts(rng):
    # Every chunk is 1 and K is one less than N, so every chunk is its own piece.
    return {"arr": [1] * 50000, "k": 49999}
