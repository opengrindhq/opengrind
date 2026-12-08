# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 5000


def random_text(rng):
    return {"text": "".join(chr(97 + rng.int(0, 25)) for _ in range(N))}


def one_letter(rng):
    return {"text": "z" * N}


def repeating_triple(rng):
    # abc repeated 1666 times, then ab: exactly 5000 letters.
    return {"text": "abc" * (N // 3) + "ab"}
