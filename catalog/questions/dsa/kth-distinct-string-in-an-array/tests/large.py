"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

LOWER = "abcdefghijklmnopqrstuvwxyz"


def random_words(rng):
    arr = []
    for _ in range(1000):
        size = rng.int(1, 5)
        word = ""
        for _ in range(size):
            word += LOWER[rng.int(0, 25)]
        arr.append(word)
    return {"arr": arr, "k": rng.int(1, 1000)}


def crowded_words(rng):
    # Only 40 different strings, each drawn about 25 times: almost nothing appears exactly once.
    pool = [LOWER[i % 26] + LOWER[i // 26] for i in range(40)]
    arr = []
    for _ in range(1000):
        arr.append(pool[rng.int(0, 39)])
    return {"arr": arr, "k": rng.int(1, 1000)}


def distinct_words(rng):
    # A thousand different five-letter strings, all distinct, so the answer is the k-th entry.
    arr = []
    for i in range(1000):
        arr.append(LOWER[i % 26] + LOWER[(i // 26) % 26] + LOWER[(i // 676) % 26] + "xy")
    return {"arr": arr, "k": rng.int(1, 1000)}
