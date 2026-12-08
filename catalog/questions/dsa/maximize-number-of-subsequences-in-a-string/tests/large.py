"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def all_a_doubled(rng):
    # Every letter is the same, so the pattern's two letters are equal and the count is at its largest.
    return {"text": "a" * 100000, "pattern": "aa"}


def half_and_half(rng):
    # The first half is a's and the second half is b's, so the existing matches alone pass 2 * 10^9.
    return {"text": "a" * 50000 + "b" * 50000, "pattern": "ab"}


def mixed_letters(rng):
    # Random letters from a to e, with a random two-letter pattern drawn from the same letters.
    text = "".join(chr(97 + rng.int(0, 4)) for _ in range(100000))
    pattern = chr(97 + rng.int(0, 4)) + chr(97 + rng.int(0, 4))
    return {"text": text, "pattern": pattern}
