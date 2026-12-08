N = 100_000


def random_words(rng):
    return {"words": ["".join(chr(97 + rng.int(0, 25)) for _ in range(rng.int(1, 10))) for _ in range(N)], "costs": [rng.int(0, 10_000) for _ in range(N)]}


def sorted_chain(rng):
    words = sorted(["".join(chr(97 + rng.int(0, 25)) for _ in range(rng.int(1, 10))) for _ in range(N)])
    return {"words": words, "costs": [rng.int(0, 10_000) for _ in range(N)]}


def full_costs(rng):
    return {"words": ["".join(chr(97 + rng.int(0, 25)) for _ in range(rng.int(1, 10))) for _ in range(N)], "costs": [10_000] * N}
