# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.


def random_rows(rng):
    # 100 sorted rows of 2000 random values: almost surely no value is in every row.
    return {'matrix': [sorted(rng.int(0, 1000000000) for _ in range(2000)) for _ in range(100)]}


def shared_rows(rng):
    # One value is planted in every row, so an answer exists; its position in each row is random.
    common = rng.int(0, 1000000000)
    matrix = []
    for _ in range(100):
        row = [rng.int(0, 1000000000) for _ in range(1999)] + [common]
        matrix.append(sorted(row))
    return {'matrix': matrix}


def all_max(rng):
    # Every value at the limit, in a full matrix.
    return {'matrix': [[1000000000] * 2000 for _ in range(100)]}
