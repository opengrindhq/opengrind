N = 100_000
ALPHABET = 'abcdefghijklmnopqrstuvwxyz0123456789'


def random_table(rng):
    rows = []
    for _ in range(N):
        row = []
        for _ in range(3):
            length = rng.int(0, 4)
            row.append(''.join(ALPHABET[rng.int(0, 35)] for _ in range(length)))
        rows.append(row)
    return {'rows': rows, 'column': rng.int(0, 2), 'op': 'INCLUDES', 'value': 'a'}


def all_match(rng):
    # Every cell is a ten-character string equal to the value, so every row passes.
    return {'rows': [['9999999999', 'x'] for _ in range(N)], 'column': 0, 'op': 'EQ', 'value': '9999999999'}


def shuffled(rng):
    # Six-digit numbers in random order; the test keeps those above 050000.
    vals = list(range(N))
    rng.shuffle(vals)
    rows = [[str(v).zfill(6), 'k'] for v in vals]
    return {'rows': rows, 'column': 0, 'op': 'GT', 'value': '050000'}
