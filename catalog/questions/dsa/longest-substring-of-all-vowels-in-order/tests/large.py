"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500_000
VOWELS = "aeiou"


def random_vowels(rng):
    return {"word": "".join(VOWELS[rng.int(0, 4)] for _ in range(N))}


def sorted_run(rng):
    # Sorted, so the whole word is one run that holds all five vowels.
    letters = [VOWELS[rng.int(0, 4)] for _ in range(N)]
    letters.sort()
    return {"word": "".join(letters)}


def all_a(rng):
    return {"word": "a" * N}


def blocky(rng):
    # Short sorted pieces joined together, so the drops fall at random places.
    parts, total = [], 0
    while total < N:
        size = rng.int(1, 40)
        parts.append("".join(sorted(VOWELS[rng.int(0, 4)] for _ in range(size))))
        total += size
    return {"word": "".join(parts)[:N]}
