"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

# Words are at most 300 letters long, so the large ones use exactly 300.


def random_word(rng):
    return {"word": "".join(chr(65 + rng.int(0, 25)) for _ in range(300))}


def few_keys(rng):
    # Only three different keys, so most letters repeat a key a finger is already resting on.
    return {"word": "".join(chr(65 + rng.int(0, 2) * 25 // 2) for _ in range(300))}


def short_random_word(rng):
    return {"word": "".join(chr(65 + rng.int(0, 25)) for _ in range(rng.int(2, 12)))}
