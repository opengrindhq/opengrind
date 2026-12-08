"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def _letters(rng):
    return "".join(chr(97 + rng.int(0, 25)) for _ in range(N))


def random_big(rng):
    return {
        "s": _letters(rng),
        "pairs": [[rng.int(0, N - 1), rng.int(0, N - 1)] for _ in range(N)],
    }


def chain_big(rng):
    # Every position trades with the next one, so the whole string is one group.
    return {
        "s": _letters(rng),
        "pairs": [[i, i + 1] for i in range(N - 1)],
    }


def blocks_big(rng):
    # Blocks of ten positions, chained inside each block and never across blocks.
    return {
        "s": _letters(rng),
        "pairs": [[i, i + 1] for i in range(N - 1) if i % 10 != 9],
    }


def no_pairs_big(rng):
    return {"s": _letters(rng), "pairs": []}
