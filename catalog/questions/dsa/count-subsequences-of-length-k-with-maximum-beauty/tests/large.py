"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200_000


def random_letters(rng):
    letters = [chr(97 + rng.int(0, 25)) for _ in range(N)]
    return {"s": "".join(letters), "k": rng.int(1, 26)}


def even_letters(rng):
    # 200,000 letters over 26 letters: 8 letters appear 7,693 times and the rest 7,692 times.
    letters = [chr(97 + i % 26) for i in range(N)]
    rng.shuffle(letters)
    return {"s": "".join(letters), "k": 5}


def skewed_letters(rng):
    # One letter fills almost the whole string; the other ten places hold random other letters.
    letters = ["a"] * (N - 10) + [chr(98 + rng.int(0, 24)) for _ in range(10)]
    rng.shuffle(letters)
    return {"s": "".join(letters), "k": rng.int(2, 6)}
