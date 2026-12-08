"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_text(rng):
    s = "".join(chr(rng.int(97, 100)) for _ in range(N))
    c = chr(rng.int(97, 100))
    return {"s": s, "c": c}


def all_absent(rng):
    return {"s": "a" * N, "c": "z"}


def single_at_random(rng):
    pos = rng.int(0, N - 1)
    cells = ["a"] * N
    cells[pos] = "z"
    return {"s": "".join(cells), "c": "z"}
