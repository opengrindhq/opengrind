N = 10000


def random_sparse(rng):
    words = []
    value = 0
    for _ in range(N):
        if rng.int(0, 1) == 0:
            words.append('')
        else:
            value += rng.int(1, 9)
            s = ''
            for k in range(5, -1, -1):
                s += chr(97 + (value // 26 ** k) % 26)
            words.append(s)
    idx = rng.int(0, N - 1)
    while words[idx] == '':
        idx = (idx + 1) % N
    return {'words': words, 'target': words[idx]}


def mostly_empty(rng):
    words = [''] * N
    slots = sorted(rng.sample(list(range(N)), 20))
    for i, pos in enumerate(slots):
        words[pos] = chr(97 + i)
    return {'words': words, 'target': chr(97 + rng.int(0, 19))}


def dense_absent(rng):
    words = []
    for i in range(N):
        s = ''
        for k in range(5, -1, -1):
            s += chr(97 + (i * 3 // 26 ** k) % 26)
        words.append(s)
    j = rng.int(0, N - 1)
    t = ''
    for k in range(5, -1, -1):
        t += chr(97 + ((j * 3 + 1) // 26 ** k) % 26)
    return {'words': words, 'target': t}
