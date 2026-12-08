"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_text(rng):
    return {"text": "".join(chr(97 + rng.int(0, 25)) for _ in range(N))}


def one_long_run(rng):
    head = "".join(chr(97 + rng.int(0, 25)) for _ in range(40_000))
    return {"text": head + "k" * 60_000}


def alternating_pair(rng):
    return {"text": "ab" * 50_000}
