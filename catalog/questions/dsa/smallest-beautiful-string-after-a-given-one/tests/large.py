"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100000


def _beautiful(rng, k):
    # Each letter is picked at random from the letters that avoid the two before it.
    t = []
    for _ in range(N):
        bad = t[-2:]
        choices = [c for c in range(k) if c not in bad]
        t.append(choices[rng.int(0, len(choices) - 1)])
    return "".join(chr(97 + c) for c in t)


def random_k26(rng):
    return {"s": _beautiful(rng, 26), "k": 26}


def random_k4(rng):
    return {"s": _beautiful(rng, 4), "k": 4}


def largest_k26(rng):
    # Always take the largest letter that is allowed. This gives the largest beautiful string of this length.
    t = []
    for _ in range(N):
        bad = t[-2:]
        t.append(max(c for c in range(26) if c not in bad))
    return {"s": "".join(chr(97 + c) for c in t), "k": 26}
