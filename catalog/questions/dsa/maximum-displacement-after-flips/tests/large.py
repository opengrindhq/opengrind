"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_commands(rng):
    chars = []
    for _ in range(N):
        chars.append("S" if rng.int(0, 1) == 0 else "R")
    return {"commands": "".join(chars), "flips": rng.int(0, N)}


def back_row(rng):
    return {"commands": "R" * N, "flips": 70_000}


def alternating_row(rng):
    return {"commands": "SR" * (N // 2), "flips": rng.int(0, N)}
