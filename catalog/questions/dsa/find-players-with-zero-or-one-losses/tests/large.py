"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_matches(rng):
    # Random pairs of players out of 100,000, with no pair repeated.
    seen = set()
    matches = []
    while len(matches) < 100000:
        winner = rng.int(1, 100000)
        loser = rng.int(1, 100000)
        if winner != loser and (winner, loser) not in seen:
            seen.add((winner, loser))
            matches.append([winner, loser])
    return {"matches": matches}


def everyone_loses_to_one(rng):
    # Player 100,000 loses 99,999 matches; every other player has never lost.
    return {"matches": [[i, 100000] for i in range(1, 100000)]}


def chain_shuffled(rng):
    # Player i beats player i + 1, so each player but the first loses exactly once. Order is shuffled.
    matches = [[i, i + 1] for i in range(1, 100000)]
    rng.shuffle(matches)
    return {"matches": matches}
