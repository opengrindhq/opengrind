"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100


def random_row(rng):
    blocks = "".join("W" if rng.int(0, 1) == 0 else "B" for _ in range(N))
    return {"blocks": blocks, "k": rng.int(1, N)}


def all_white_row(rng):
    return {"blocks": "W" * N, "k": N}


def alternating_row(rng):
    return {"blocks": "BW" * (N // 2), "k": N - 1}
