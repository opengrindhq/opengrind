"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000


def random_letters(rng):
    return {"word": "".join(chr(97 + rng.int(0, 25)) for _ in range(N))}


def skewed_letters(rng):
    return {"word": "".join("a" if rng.int(1, 2) == 1 else chr(97 + rng.int(0, 25)) for _ in range(N))}


def even_cycle(rng):
    return {"word": "".join(chr(97 + i % 26) for i in range(N))}
