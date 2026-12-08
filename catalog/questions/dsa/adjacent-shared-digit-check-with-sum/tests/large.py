N = 100_000


def random_ids(rng):
    return {'ids': [rng.int(0, 1_000_000_000) for _ in range(N)]}


def leading_one_chain(rng):
    return {'ids': [rng.int(100_000_000, 199_999_999) for _ in range(N)]}


def late_break(rng):
    ids = []
    for _ in range(N - 1):
        digits = '1' + ''.join(str(rng.int(1, 3)) for _ in range(7))
        ids.append(int(digits))
    ids.append(44444444)
    return {'ids': ids}
