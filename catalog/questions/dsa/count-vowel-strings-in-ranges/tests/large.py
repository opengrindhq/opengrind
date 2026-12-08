"""Generators for the medium and large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and
returns the arguments by name. Expected outputs are computed by the build, never written here."""


def _letters(rng, length):
    return "".join(chr(ord("a") + rng.int(0, 25)) for _ in range(length))


def _ranges(rng, count, size):
    out = []
    for _ in range(count):
        left = rng.int(0, size - 1)
        out.append([left, rng.int(left, size - 1)])
    return out


def medium_random(rng):
    words = [_letters(rng, rng.int(1, 3)) for _ in range(300)]
    return {"words": words, "queries": _ranges(rng, 300, 300)}


def large_random(rng):
    # Lengths of 1 to 3 keep the total at most 300,000, the limit.
    words = [_letters(rng, rng.int(1, 3)) for _ in range(100_000)]
    return {"words": words, "queries": _ranges(rng, 100_000, 100_000)}


def large_long_words(rng):
    # 7,500 words of 40 letters is exactly the total length limit.
    words = [_letters(rng, 40) for _ in range(7_500)]
    return {"words": words, "queries": _ranges(rng, 100_000, 7_500)}


def large_all_vowels(rng):
    # Every word is a single vowel, so every word counts and each answer is the range length.
    vowels = "aeiou"
    words = [vowels[rng.int(0, 4)] for _ in range(100_000)]
    return {"words": words, "queries": _ranges(rng, 100_000, 100_000)}
