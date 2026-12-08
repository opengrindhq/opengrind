"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 1000
PAIRS = 10_000


def judge_row(rng):
    # One judge at a random label: everyone else trusts them, and they trust nobody.
    judge = rng.int(1, N)
    pairs = [[i, judge] for i in range(1, N + 1) if i != judge]
    seen = set((a, b) for a, b in pairs)
    while len(pairs) < PAIRS:
        a = rng.int(1, N)
        b = rng.int(1, N)
        if a == b or a == judge or (a, b) in seen:
            continue
        seen.add((a, b))
        pairs.append([a, b])
    rng.shuffle(pairs)
    return {"n": N, "trust": pairs}


def random_trust(rng):
    # Ten thousand distinct random pairs: nobody is trusted by everyone and trusts no one.
    seen = set()
    pairs = []
    while len(pairs) < PAIRS:
        a = rng.int(1, N)
        b = rng.int(1, N)
        if a == b or (a, b) in seen:
            continue
        seen.add((a, b))
        pairs.append([a, b])
    return {"n": N, "trust": pairs}
