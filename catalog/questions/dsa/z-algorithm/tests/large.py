"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def random_ab(rng):
    text = "".join(chr(97 + rng.int(0, 1)) for _ in range(10_000))
    pattern = "".join(chr(97 + rng.int(0, 1)) for _ in range(3))
    return {"text": text, "pattern": pattern}


def all_a_half(rng):
    # Every window matches the start of the run: many overlapping answers (5,001 of them).
    return {"text": "a" * 10_000, "pattern": "a" * 5_000}


def full_random(rng):
    # The pattern is the whole text: the answer is 1 at the limit.
    text = "".join(chr(97 + rng.int(0, 25)) for _ in range(10_000))
    return {"text": text, "pattern": text}
