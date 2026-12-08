N = 100000
LETTERS = 'abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ'


def random_names(rng):
    names = []
    for _ in range(N):
        length = rng.int(1, 10)
        names.append(''.join(LETTERS[rng.int(0, 51)] for _ in range(length)))
    return {'names': names}


def few_distinct(rng):
    pool = []
    for _ in range(50):
        length = rng.int(1, 10)
        pool.append(''.join(LETTERS[rng.int(0, 51)] for _ in range(length)))
    return {'names': [pool[rng.int(0, 49)] for _ in range(N)]}


def all_distinct(rng):
    names = []
    for i in range(N):
        x = i
        s = ''
        for _ in range(3):
            s += LETTERS[x % 52]
            x //= 52
        names.append(s)
    rng.shuffle(names)
    return {'names': names}
