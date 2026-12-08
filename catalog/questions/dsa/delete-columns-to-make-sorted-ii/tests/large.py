"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100  # words
L = 100  # letters per word


def all_z(rng):
    return {"strs": ["z" * L] * N}


def big_random(rng):
    return {"strs": ["".join(chr(97 + rng.int(0, 25)) for _ in range(L)) for _ in range(N)]}


def big_sorted(rng):
    # Each column rises from the top down, so every word is already in order against the next one.
    columns = [sorted(rng.int(0, 25) for _ in range(N)) for _ in range(L)]
    return {"strs": ["".join(chr(97 + columns[c][r]) for c in range(L)) for r in range(N)]}
