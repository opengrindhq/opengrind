"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000


def medium_random(rng):
    return {"rolls": [rng.int(1, 5) for _ in range(40)], "k": 5}


def random_rolls(rng):
    return {"rolls": [rng.int(1, 10) for _ in range(N)], "k": 10}


def permutation_rolls(rng):
    # Every face from 1 to 100,000 shows up exactly once, in a random order.
    p = list(range(1, N + 1))
    rng.shuffle(p)
    return {"rolls": p, "k": N}


def thousand_faces(rng):
    return {"rolls": [rng.int(1, 1000) for _ in range(N)], "k": 1000}
