# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def random_cases(rng):
    letters = [chr(ord("A") + rng.int(0, 25)) for _ in range(10)]
    marks = [[rng.int(0, 100) for _ in range(3)] for _ in range(10)]
    return {"initials": letters, "marks": marks}


def all_max(rng):
    return {"initials": ["Z"] * 10, "marks": [[100, 100, 100] for _ in range(10)]}


def small_values(rng):
    letters = [chr(ord("A") + rng.int(0, 25)) for _ in range(10)]
    marks = [[rng.int(0, 2) for _ in range(3)] for _ in range(10)]
    return {"initials": letters, "marks": marks}
