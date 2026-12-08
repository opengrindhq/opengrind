"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

ALPHABET = "abcdefghijklmnopqrstuvwxyz"


def shifted_families(rng):
    # Twenty base words, each shifted by a random amount, so many strings share a group.
    bases = []
    for _ in range(20):
        bases.append([rng.int(0, 25) for _ in range(rng.int(1, 50))])
    words = []
    for _ in range(200):
        base = bases[rng.int(0, 19)]
        shift = rng.int(0, 25)
        words.append("".join(ALPHABET[(c + shift) % 26] for c in base))
    return {"strings": words}


def random_long(rng):
    words = []
    for _ in range(200):
        words.append("".join(ALPHABET[rng.int(0, 25)] for _ in range(50)))
    return {"strings": words}
