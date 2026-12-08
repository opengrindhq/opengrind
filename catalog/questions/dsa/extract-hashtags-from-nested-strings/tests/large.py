# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def random_rows(rng):
    rows = []
    for _ in range(10_000):
        row = []
        for _ in range(10):
            n = rng.int(0, 20)
            row.append(''.join('ab #1'[rng.int(0, 4)] for _ in range(n)))
        rows.append(row)
    return {'rows': rows}


def dense_tags(rng):
    rows = []
    for _ in range(10_000):
        row = []
        for _ in range(10):
            n = rng.int(0, 20)
            row.append(''.join('ab #'[rng.int(0, 3)] for _ in range(n)))
        rows.append(row)
    return {'rows': rows}


def plain_row(rng):
    return {'rows': [['plain text'] * 100_000]}
