"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 20000
ALPHA = list("abcdefghijklmnopqrstuvwxyz")
POOL = list("abcdefghij")


def random_words(rng):
    # Ten letters to choose from, so many words repeat or link to each other.
    return {"words": ["".join(rng.sample(POOL, rng.int(1, 10))) for _ in range(N)]}


def chain_words(rng):
    # A walk where each word is one move from the one before it, with an occasional jump to a new group.
    current = set(rng.sample(ALPHA, 13))
    words = []
    for _ in range(N):
        words.append("".join(rng.sample(sorted(current), len(current))))
        outside = [c for c in ALPHA if c not in current]
        move = rng.int(0, 9)
        if move < 4 and outside and len(current) < 26:
            current.add(rng.sample(outside, 1)[0])
        elif move < 8 and len(current) > 1:
            current.remove(rng.sample(sorted(current), 1)[0])
        elif move < 9 and outside and len(current) > 1:
            current.remove(rng.sample(sorted(current), 1)[0])
            current.add(rng.sample(outside, 1)[0])
        else:
            current = set(rng.sample(ALPHA, rng.int(1, 26)))
    rng.shuffle(words)
    return {"words": words}


def equal_words(rng):
    # Every word is a rearrangement of the same thirteen letters: one group, many repeats.
    base = rng.sample(ALPHA, 13)
    return {"words": ["".join(rng.sample(base, 13)) for _ in range(N)]}
