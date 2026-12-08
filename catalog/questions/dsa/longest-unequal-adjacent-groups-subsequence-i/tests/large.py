"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def large_random_groups(rng):
    # Each word is three letters; the first two letters give its place, so all 100 words are distinct.
    words = [chr(97 + i % 26) + chr(97 + i // 26) + chr(97 + rng.int(0, 25)) for i in range(N)]
    groups = [rng.int(0, 1) for _ in range(N)]
    return {"words": words, "groups": groups}


def large_alternating(rng):
    # Groups switch at every position, so the whole list is a valid pick.
    words = [chr(97 + i % 26) + chr(97 + i // 26) + "a" for i in range(N)]
    groups = [i % 2 for i in range(N)]
    return {"words": words, "groups": groups}


def large_one_group(rng):
    # Every word is in group 0, so only one word can be picked.
    words = [chr(97 + i % 26) + chr(97 + i // 26) + "z" for i in range(N)]
    return {"words": words, "groups": [0] * N}
