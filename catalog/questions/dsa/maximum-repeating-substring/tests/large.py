def large_all_equal(rng):
    return {"sequence": "a" * 100, "word": "a" * rng.int(1, 10)}


def large_repeating_pattern(rng):
    word = "code"
    return {"sequence": word * 25, "word": word}


def large_random_chars(rng):
    chars = "abcdefghijklmnopqrstuvwxyz"
    seq = "".join(chars[rng.int(0, 25)] for _ in range(100))
    w = "".join(chars[rng.int(0, 25)] for _ in range(3))
    return {"sequence": seq, "word": w}
