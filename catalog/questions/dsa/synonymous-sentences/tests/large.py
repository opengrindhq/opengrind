"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _names(rng, count):
    # Distinct words: three copies of a letter, shuffled so the pairing changes with the seed.
    names = [chr(97 + i) * 3 for i in range(count)]
    rng.shuffle(names)
    return names


def fan_pairs(rng):
    # 8 disjoint pairs and a sentence of the 8 left words: 2 choices per position, 256 sentences.
    names = _names(rng, 16)
    return {"pairs": names, "sentence": [names[i] for i in range(0, 16, 2)]}


def random_pairs(rng):
    # 8 disjoint pairs and a sentence of 8 random words from them, repeats allowed.
    names = _names(rng, 16)
    return {"pairs": names, "sentence": [names[rng.int(0, 15)] for _ in range(8)]}


def random_small(rng):
    # Random size up to 8 pairs and 8 words, disjoint pairs so the answer stays small.
    n = rng.int(1, 8)
    m = rng.int(1, 8)
    names = _names(rng, 2 * n)
    return {"pairs": names, "sentence": [names[rng.int(0, 2 * n - 1)] for _ in range(m)]}
