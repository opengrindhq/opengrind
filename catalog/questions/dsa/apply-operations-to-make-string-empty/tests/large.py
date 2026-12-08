"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500_000
ALPHABET = "abcdefghijklmnopqrstuvwxyz"


def random_letters(rng):
    return {"s": "".join(ALPHABET[rng.int(0, 25)] for _ in range(N))}


def single_letter_run(rng):
    # One letter repeated: every round removes just one copy, so the rounds run as long as the string.
    return {"s": "z" * N}


def alphabet_cycle(rng):
    # The alphabet repeated over and over; the first few letters come one copy ahead, so the top count is shared.
    return {"s": (ALPHABET * (N // 26 + 1))[:N]}
