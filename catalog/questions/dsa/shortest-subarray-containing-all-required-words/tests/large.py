N = 100_000


def random_letters(rng):
    return {"words": [chr(97 + rng.int(0, 25)) for _ in range(N)], "required": ["a", "e", "i", "o", "u"]}


def random_pairs(rng):
    words = [chr(97 + rng.int(0, 25)) + chr(97 + rng.int(0, 25)) for _ in range(N)]
    required = [chr(97 + i // 26) + chr(97 + i % 26) for i in range(50)]
    return {"words": words, "required": required}


def sparse_row(rng):
    words = ["a"] * N
    words[rng.int(0, 49_000)] = "x"
    words[rng.int(50_000, 99_999)] = "y"
    return {"words": words, "required": ["x", "y"]}
