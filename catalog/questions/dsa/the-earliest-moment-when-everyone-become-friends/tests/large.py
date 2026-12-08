"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100


def _pairs(rng, people):
    pairs = [[a, b] for a in people for b in people if a < b]
    rng.shuffle(pairs)
    return pairs


def _logs(rng, pairs):
    stamps = rng.sample(range(0, 10**9 + 1), len(pairs))
    logs = []
    for stamp, (a, b) in zip(stamps, pairs):
        if rng.int(0, 1):
            a, b = b, a
        logs.append([stamp, a, b])
    return logs


def all_pairs_shuffled(rng):
    # Every pair of people becomes friends once, in random order.
    return {"n": N, "logs": _logs(rng, _pairs(rng, range(N)))}


def all_but_one(rng):
    # Person 99 never makes a friend.
    return {"n": N, "logs": _logs(rng, _pairs(rng, range(N - 1)))}


def sparse_random(rng):
    seen = set()
    pairs = []
    while len(pairs) < 300:
        a, b = rng.int(0, N - 1), rng.int(0, N - 1)
        if a < b and (a, b) not in seen:
            seen.add((a, b))
            pairs.append([a, b])
    return {"n": N, "logs": _logs(rng, pairs)}
