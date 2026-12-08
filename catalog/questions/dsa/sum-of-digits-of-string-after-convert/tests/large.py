"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100


def random_text(rng):
    letters = "".join(chr(rng.int(97, 122)) for _ in range(N))
    return {"s": letters, "k": rng.int(1, 10)}


def all_z_text(rng):
    return {"s": "z" * N, "k": 10}


def alphabet_cycle(rng):
    return {"s": ("abcdefghijklmnopqrstuvwxyz" * 4)[:N], "k": 1}
