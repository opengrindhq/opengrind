"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def all_zeros(rng):
    # Every position is a zero and the jump can be any length from 1 up to the longest allowed.
    return {"s": "0" * N, "min_jump": 1, "max_jump": N - 1}


def random_string(rng):
    # Mostly zeros with random ones, and a jump range drawn at random.
    chars = ["0" if rng.int(1, 10) <= 7 else "1" for _ in range(N)]
    chars[0] = "0"
    chars[-1] = "0"
    return {"s": "".join(chars), "min_jump": rng.int(1, 300), "max_jump": rng.int(40_000, 99_999)}


def far_jump(rng):
    # Only the two ends are zeros, and the one allowed jump is the longest possible.
    return {"s": "0" + "1" * (N - 2) + "0", "min_jump": N - 1, "max_jump": N - 1}
