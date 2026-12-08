"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_scores(rng):
    # 10,000 different scores picked at random from the whole allowed range.
    return {"score": rng.sample(list(range(0, 1_000_001)), 10_000)}


def rising_scores(rng):
    # 10,000 scores that rise steadily, so the first athlete in the list is the last place.
    return {"score": [i * 100 for i in range(10_000)]}
