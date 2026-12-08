"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500


def _random_pairs(rng):
    people = list(range(N))
    rng.shuffle(people)
    return [[people[k], people[k + 1]] for k in range(0, N, 2)]


def random_friends(rng):
    pairs = _random_pairs(rng)
    preferences = []
    for i in range(N):
        others = [j for j in range(N) if j != i]
        rng.shuffle(others)
        preferences.append(others)
    return {"n": N, "preferences": preferences, "pairs": pairs}


def rotated_friends(rng):
    # Everyone ranks the others by how far they sit around the circle, so many wishes cross.
    pairs = _random_pairs(rng)
    preferences = [[(i + step) % N for step in range(1, N)] for i in range(N)]
    return {"n": N, "preferences": preferences, "pairs": pairs}


def partners_first(rng):
    pairs = _random_pairs(rng)
    partner = [0] * N
    for a, b in pairs:
        partner[a] = b
        partner[b] = a
    preferences = []
    for i in range(N):
        rest = [j for j in range(N) if j != i and j != partner[i]]
        rng.shuffle(rest)
        preferences.append([partner[i]] + rest)
    return {"n": N, "preferences": preferences, "pairs": pairs}
