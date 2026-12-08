"""Generators for the large tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def all_one_no_match(rng):
    # Every student wants 1 and every sandwich is 0: nobody eats.
    return {"students": [1] * N, "sandwiches": [0] * N}


def random_mix(rng):
    return {
        "students": [rng.int(0, 1) for _ in range(N)],
        "sandwiches": [rng.int(0, 1) for _ in range(N)],
    }


def skewed(rng):
    # Most students want 1 and most sandwiches are 0, so a long run of students is left over.
    students = [1 if rng.int(1, 10) <= 8 else 0 for _ in range(N)]
    sandwiches = [0 if rng.int(1, 10) <= 8 else 1 for _ in range(N)]
    return {"students": students, "sandwiches": sandwiches}
