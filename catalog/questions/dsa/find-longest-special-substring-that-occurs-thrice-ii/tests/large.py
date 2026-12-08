"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200_000


def random_letters(rng):
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(N))}


def one_letter(rng):
    return {"s": "k" * N}


def random_blocks(rng):
    # Short runs of random letters, back to back: the answer depends on how the blocks of each letter add up.
    parts = []
    total = 0
    while total < N:
        length = min(rng.int(1, 40), N - total)
        parts.append(chr(97 + rng.int(0, 25)) * length)
        total += length
    return {"s": "".join(parts)}
