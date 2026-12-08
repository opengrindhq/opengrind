N_DIGITS = 15


def random_expression(rng):
    ops = '+-*'
    parts = []
    for i in range(N_DIGITS):
        if i:
            parts.append(ops[rng.int(0, 2)])
        parts.append(str(rng.int(0, 9)))
    return {'expression': ''.join(parts)}


def all_nines(rng):
    return {'expression': '*'.join(['9'] * N_DIGITS)}


def alternating_row(rng):
    parts = []
    for i in range(N_DIGITS):
        if i:
            parts.append('-' if i % 2 else '*')
        parts.append(str(rng.int(0, 9)))
    return {'expression': ''.join(parts)}
