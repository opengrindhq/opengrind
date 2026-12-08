"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100
LEGS = 100


def _next_checkpoint(rng, prev, n):
    # Any sector other than prev, picked at random.
    v = rng.int(1, n - 1)
    if v >= prev:
        v += 1
    return v


def random_laps(rng):
    rounds = [rng.int(1, N)]
    for _ in range(LEGS):
        rounds.append(_next_checkpoint(rng, rounds[-1], N))
    return {"n": N, "rounds": rounds}


def reverse_biased(rng):
    # Starts in the top part of the track and finishes in the bottom part, so the race wraps past sector n.
    rounds = [rng.int(60, N)]
    for _ in range(LEGS - 1):
        rounds.append(_next_checkpoint(rng, rounds[-1], N))
    last = rng.int(1, 40)
    if last == rounds[-1]:
        last = 41
    rounds.append(last)
    return {"n": N, "rounds": rounds}


def alternating_pair(rng):
    # Two sectors visited in turn, so the race starts and ends on the same sector.
    a = rng.int(1, N)
    b = _next_checkpoint(rng, a, N)
    rounds = [a if i % 2 == 0 else b for i in range(LEGS + 1)]
    return {"n": N, "rounds": rounds}
