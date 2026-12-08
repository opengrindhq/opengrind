"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def split_random(rng):
    # Team A wins between 50,001 and 99,999 games, so there is always one winner. The order is shuffled.
    wins_a = rng.int(50_001, 99_999)
    outcomes = ["A"] * wins_a + ["B"] * (N - wins_a)
    rng.shuffle(outcomes)
    return {"outcomes": outcomes}


def skewed_row(rng):
    # Team A wins all but one game.
    outcomes = ["A"] * (N - 1) + ["B"]
    rng.shuffle(outcomes)
    return {"outcomes": outcomes}


def b_majority(rng):
    # Team B wins between 50,001 and 99,999 games.
    wins_b = rng.int(50_001, 99_999)
    outcomes = ["B"] * wins_b + ["A"] * (N - wins_b)
    rng.shuffle(outcomes)
    return {"outcomes": outcomes}
