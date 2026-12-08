# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def random_words(rng):
    lengths = [rng.int(1, 100) for _ in range(300)]
    return {"words": ["".join(chr(97 + rng.int(0, 25)) for _ in range(n)) for n in lengths], "width": 100}


def shrinking_words(rng):
    # Word lengths fall from 100 to 1 across the row.
    lengths = [100 - (i * 99) // 299 for i in range(300)]
    return {"words": ["".join(chr(97 + rng.int(0, 25)) for _ in range(n)) for n in lengths], "width": 100}


def tiny_words(rng):
    # One-letter words at the largest width: fifty to a line, and every word is the same.
    return {"words": ["a"] * 300, "width": 100}
