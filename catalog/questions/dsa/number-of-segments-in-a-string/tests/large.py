"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 300
ALPHABET = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*()_+-=',.:"


def random_text(rng):
    # About one character in ten is a space, so segments of every length turn up.
    chars = []
    for _ in range(N):
        k = rng.int(0, len(ALPHABET) + 8)
        chars.append(" " if k >= len(ALPHABET) else ALPHABET[k])
    return {"s": "".join(chars)}


def all_spaces(rng):
    return {"s": " " * N}


def alternating(rng):
    # One character, then a space, 150 times: 150 segments, ending on a space.
    return {"s": "x " * (N // 2)}
