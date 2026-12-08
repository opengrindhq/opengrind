N = 30


def mixed_row(rng):
    marks = rng.sample(list(range(N)), 14)
    return {'pattern': ''.join('?' if i in marks else str(rng.int(0, 1)) for i in range(N))}


def marks_then_ones(rng):
    return {'pattern': '?' * 14 + '1' * 16}


def alternating_max(rng):
    return {'pattern': ''.join('?' if i % 2 == 0 and i < 28 else '0' for i in range(N))}
