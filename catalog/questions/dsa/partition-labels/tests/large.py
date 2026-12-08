"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500


def random_letters(rng):
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(N))}


def alphabet_cycle(rng):
    # The alphabet over and over: every letter comes back 26 places later, so one piece spans the string.
    return {"s": ("abcdefghijklmnopqrstuvwxyz" * 20)[:N]}


def letter_runs(rng):
    # Each letter sits in one run, so every run is its own piece: 26 pieces of about 19 letters.
    lengths = [N // 26] * 26
    for _ in range(N - sum(lengths)):
        lengths[rng.int(0, 25)] += 1
    return {"s": "".join(chr(97 + k) * lengths[k] for k in range(26))}
