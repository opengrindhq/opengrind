"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200_000


def random_letters(rng):
    # Random letters: no long overlap, so the answer is close to the word's full length.
    return {"word": "".join(chr(97 + rng.int(0, 25)) for _ in range(N)), "k": rng.int(1, 3)}


def single_break(rng):
    # All `a` except the last letter: the start never matches the end, so every letter must be replaced.
    return {"word": "a" * (N - 1) + "b", "k": 2}


def alternating(rng):
    # A short repeating pattern: the word lines up with itself after two seconds.
    return {"word": "ab" * (N // 2), "k": 3}
