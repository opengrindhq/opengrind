"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_letters(rng):
    # Ten thousand letters from all 26, with the longest wait: most letters rarely collide.
    return {"tasks": [chr(65 + rng.int(0, 25)) for _ in range(10_000)], "n": 100}


def heavy_letter(rng):
    # Nine in ten jobs are one letter, the rest spread over the other 25, shuffled. The busy letter sets a long schedule.
    tasks = ["A"] * 9_000 + [chr(66 + rng.int(0, 24)) for _ in range(1_000)]
    rng.shuffle(tasks)
    return {"tasks": tasks, "n": 100}


def two_letters(rng):
    # Two letters mixed at random with the longest wait, so idle slots dominate the schedule.
    return {"tasks": [chr(65 + rng.int(0, 1)) for _ in range(10_000)], "n": 100}
