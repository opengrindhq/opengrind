"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

VOTERS = 1000
TEAMS = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"


def random_votes(rng):
    votes = []
    for _ in range(VOTERS):
        order = list(TEAMS)
        rng.shuffle(order)
        votes.append("".join(order))
    return {"votes": votes}


def cyclic_votes(rng):
    # Each vote is the alphabet rotated by a different amount, so every team gets a spread of positions.
    return {"votes": [TEAMS[i % 26:] + TEAMS[:i % 26] for i in range(VOTERS)]}


def near_tie(rng):
    # Every vote is the alphabet with one pair of neighbours swapped, so the counts stay close.
    votes = []
    for _ in range(VOTERS):
        order = list(TEAMS)
        k = rng.int(0, 24)
        order[k], order[k + 1] = order[k + 1], order[k]
        votes.append("".join(order))
    return {"votes": votes}
