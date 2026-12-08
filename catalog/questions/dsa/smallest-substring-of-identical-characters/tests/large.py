"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_string(rng):
    return {"s": "".join("1" if rng.int(0, 1) else "0" for _ in range(N)), "num_ops": rng.int(0, N)}


def block_string(rng):
    # Blocks of seven equal characters, alternating.
    return {"s": "".join("0" if (i // 7) % 2 == 0 else "1" for i in range(N)), "num_ops": rng.int(0, 150)}


def ones_then_zero(rng):
    return {"s": "1" * (N - 1) + "0", "num_ops": rng.int(0, 5)}


def all_zeros(rng):
    return {"s": "0" * N, "num_ops": N}
