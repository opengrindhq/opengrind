"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000


def random_letters(rng):
    # Random letters from a small alphabet, so repeats come quickly.
    return {"s": "".join(chr(ord("a") + rng.int(0, 5)) for _ in range(N))}


def alphabet_cycle(rng):
    # The alphabet over and over, so every piece is a run of distinct letters.
    return {"s": ("abcdefghijklmnopqrstuvwxyz" * (N // 26 + 1))[:N]}


def single_letter(rng):
    # One letter repeated: every letter starts a piece of its own.
    return {"s": "q" * N}
