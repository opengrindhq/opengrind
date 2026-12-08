"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

SIZE = 8
QUESTIONS = 8


def random_pair(rng):
    students = [[rng.int(0, 1) for _ in range(QUESTIONS)] for _ in range(SIZE)]
    mentors = [[rng.int(0, 1) for _ in range(QUESTIONS)] for _ in range(SIZE)]
    return {"students": students, "mentors": mentors}


def all_ones_pair(rng):
    return {"students": [[1] * QUESTIONS for _ in range(SIZE)], "mentors": [[1] * QUESTIONS for _ in range(SIZE)]}


def checker_pair(rng):
    students = [[(i + k) % 2 for k in range(QUESTIONS)] for i in range(SIZE)]
    mentors = [[(j * 3 + k) % 2 for k in range(QUESTIONS)] for j in range(SIZE)]
    return {"students": students, "mentors": mentors}
