"""Generators for large tests. Uses harness rng methods."""

N = 1000


def large_all_equal(rng):
    chars = "abcdefghij"
    arr = [c for c in chars for _ in range(100)]
    rng.shuffle(arr)
    return {"s": "".join(arr)}


def large_random(rng):
    letters = "abcdefghijklmnopqrstuvwxyz"
    return {"s": "".join(letters[rng.int(0, 25)] for _ in range(N))}
