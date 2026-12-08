"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 500
# Mostly right and down, so many suffixes run into an edge partway through and stop early.
LETTERS = "RRRDDLU"


def random_walk(rng):
    moves = "".join(LETTERS[rng.int(0, len(LETTERS) - 1)] for _ in range(N))
    return {"n": N, "start_pos": [rng.int(0, N - 1), rng.int(0, N - 1)], "s": moves}


def zigzag_limit(rng):
    # Every index runs for a long time before the robot reaches the far edge, so no suffix is cut short early.
    return {"n": N, "start_pos": [0, 0], "s": "RD" * (N // 2)}
