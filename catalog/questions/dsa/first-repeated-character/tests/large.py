"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 10_000


def random_string(rng):
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(N))}


def all_same(rng):
    # Every letter is the largest letter: one letter repeated to the limit.
    return {"s": "z" * N}


def tail_repeat(rng):
    # All 26 letters appear once in random order, then only the last one repeats in the tail.
    letters = [chr(97 + i) for i in range(26)]
    rng.shuffle(letters)
    return {"s": "".join(letters) + letters[25] * (N - 26)}
