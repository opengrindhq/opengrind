"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50


def same_letter(rng):
    return {"s": "k" * N}


def random_small(rng):
    # Only three letters, so repeats are everywhere.
    return {"s": "".join("abc"[rng.int(0, 2)] for _ in range(N))}


def long_blocks(rng):
    # Stretches of one letter, each 1 to 9 long, with random letters.
    out = []
    while len(out) < N:
        letter = chr(97 + rng.int(0, 25))
        out.extend([letter] * rng.int(1, 9))
    return {"s": "".join(out[:N])}


def mostly_one(rng):
    # Forty-nine a's and one b at a random place.
    chars = ["a"] * N
    chars[rng.int(0, N - 1)] = "b"
    return {"s": "".join(chars)}
