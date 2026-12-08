"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_text(rng):
    # A random mix of a and b with both counts even, at the length limit.
    a_count = rng.int(1, 49_999) * 2
    letters = ["a"] * a_count + ["b"] * (N - a_count)
    rng.shuffle(letters)
    return {"text": "".join(letters)}


def alternating_text(rng):
    # Alternating letters: many cut positions tie on counts, at the length limit.
    return {"text": "ab" * 50_000}


def two_blocks(rng):
    # All a letters, then all b letters: the only fair piece starts inside the a run.
    return {"text": "a" * 50_000 + "b" * 50_000}
