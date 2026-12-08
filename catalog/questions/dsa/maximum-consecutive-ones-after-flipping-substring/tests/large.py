"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_bits(rng):
    s = ''.join('1' if rng.int(0, 3) else '0' for _ in range(N))
    return {"s": s, "k": rng.int(1, 5000)}


def alternating_pattern(rng):
    # Zeros every other position, with a window wide enough to cover a long stretch.
    return {"s": "10" * 50000, "k": 2000}


def sparse_zeros(rng):
    chars = ['1'] * N
    for p in rng.sample(list(range(N)), 300):
        chars[p] = '0'
    return {"s": ''.join(chars), "k": rng.int(1, 100)}
