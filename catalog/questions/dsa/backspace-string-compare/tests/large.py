"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200
LETTERS_AND_HASH = "abcdefghijklmnopqrstuvwxyz#"


def random_hash_pair(rng):
    # Random letters and # at the length limit. Most pairs end up different.
    return {
        "s": "".join(LETTERS_AND_HASH[rng.int(0, 26)] for _ in range(N)),
        "t": "".join(LETTERS_AND_HASH[rng.int(0, 26)] for _ in range(N)),
    }


def hash_heavy_pair(rng):
    # About a third of each string is #, so long runs of backspaces are common.
    return {
        "s": "".join("#" if rng.int(0, 2) == 0 else chr(97 + rng.int(0, 25)) for _ in range(N)),
        "t": "".join("#" if rng.int(0, 2) == 0 else chr(97 + rng.int(0, 25)) for _ in range(N)),
    }


def matching_pair(rng):
    # Two different spellings of the same 40 letters, each padded to 200 characters with a letter-and-# pair
    # dropped in at random places. Every pair erases itself, so the two texts match.
    base = "".join(chr(97 + rng.int(0, 25)) for _ in range(40))
    spelled = []
    for _ in range(2):
        text = base
        while len(text) < N:
            at = rng.int(0, len(text))
            text = text[:at] + chr(97 + rng.int(0, 25)) + "#" + text[at:]
        spelled.append(text)
    return {"s": spelled[0], "t": spelled[1]}
