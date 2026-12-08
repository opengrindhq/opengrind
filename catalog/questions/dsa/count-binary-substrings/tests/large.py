"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def run_heavy(rng):
    # Blocks of equal digits of random length, so the answer depends on many neighbouring pairs.
    chars = []
    bit = rng.int(0, 1)
    while len(chars) < N:
        length = rng.int(1, 40)
        chars.extend(["0" if bit == 0 else "1"] * length)
        bit = 1 - bit
    return {"s": "".join(chars[:N])}


def alternating_large(rng):
    # Every block has length one: the most valid substrings the string can hold.
    return {"s": "01" * (N // 2)}


def random_bits(rng):
    return {"s": "".join("1" if rng.int(0, 1) else "0" for _ in range(N))}
