"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100


def random_hall(rng):
    seats = [rng.int(1, 100) for _ in range(N)]
    students = [rng.int(1, 100) for _ in range(N)]
    return {"seats": seats, "students": students}


def packed_far(rng):
    return {"seats": [1] * N, "students": [100] * N}


def shuffled_same(rng):
    seats = list(range(1, N + 1))
    rng.shuffle(seats)
    students = list(range(1, N + 1))
    rng.shuffle(students)
    return {"seats": seats, "students": students}
