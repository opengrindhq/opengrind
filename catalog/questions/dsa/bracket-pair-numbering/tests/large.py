"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 50000


def random_balanced(rng):
    s = []
    opened = 0
    closed = 0
    while len(s) < 2 * N:
        if opened < N and (opened == closed or rng.int(0, 1) == 0):
            s.append('(')
            opened += 1
        else:
            s.append(')')
            closed += 1
    return {'s': ''.join(s)}


def deep_nest(rng):
    return {'s': '(' * N + ')' * N}


def flat_pairs(rng):
    return {'s': '()' * N}
