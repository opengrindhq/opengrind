def large_random_letters(rng):
    alphabet = "abcdefghijklmnopqrstuvwxyz"
    chars = [alphabet[rng.int(0, 25)] for _ in range(100)]
    return {"s": "".join(chars)}


def large_repeated_cycle(rng):
    pattern = "xyz"
    return {"s": (pattern * 34)[:100]}


def large_all_identical(rng):
    ch = chr(rng.int(97, 122))
    return {"s": ch * 100}
