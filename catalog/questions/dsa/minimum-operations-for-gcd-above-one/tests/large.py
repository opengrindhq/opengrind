"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_values(rng):
    return {"values": [rng.int(1, 1_000_000_000) for _ in range(N)]}


def odd_blocks(rng):
    out = []
    for i in range(N):
        if (i // 5) % 2 == 0:
            out.append(2 * rng.int(1, 4_000_000) + 1)
        else:
            out.append(2 * rng.int(1, 4_000_000))
    return {"values": out}


def max_values(rng):
    return {"values": [999_999_999 if i % 2 == 0 else 1_000_000_000 for i in range(N)]}
