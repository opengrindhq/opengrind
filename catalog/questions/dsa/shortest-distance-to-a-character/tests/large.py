"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_text(rng):
    text = "".join(chr(97 + rng.int(0, 25)) for _ in range(N))
    # Pick c from the text itself, so it always occurs.
    return {"s": text, "c": text[rng.int(0, N - 1)]}


def dense(rng):
    # Starts with b and has about half b's after it, so each of 10,000 positions checks thousands of copies.
    text = "b" + "".join("b" if rng.int(0, 1) else "a" for _ in range(N - 1))
    return {"s": text, "c": "b"}


def single_hit(rng):
    # One q at the very end: every distance is large, and only one copy is ever checked.
    return {"s": "a" * (N - 1) + "q", "c": "q"}
