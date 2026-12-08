ALPHA = 'abcdefghijklmnopqrstuvwxyz'


def random_strings(rng):
    out = []
    for _ in range(50):
        out.append(''.join(ALPHA[rng.int(0, 25)] for _ in range(50)))
    return {'strings': out}


def all_z(rng):
    return {'strings': ['z' * 50 for _ in range(50)]}


def staircase(rng):
    out = []
    for i in range(50):
        out.append(ALPHA[i % 26] * (i + 1))
    return {'strings': out}
