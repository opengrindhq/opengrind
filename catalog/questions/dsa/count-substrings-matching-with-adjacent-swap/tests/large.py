N = 200000


def random_pair(rng):
    s = ''.join(chr(97 + rng.int(0, 2)) for _ in range(N))
    m = 60
    start = rng.int(0, N - m)
    w = list(s[start:start + m])
    k = rng.int(0, m - 2)
    w[k], w[k + 1] = w[k + 1], w[k]
    return {'s': s, 'u': ''.join(w)}


def swapped_pair(rng):
    s = ''.join(chr(97 + rng.int(0, 25)) for _ in range(N))
    m = 2000
    start = rng.int(0, N - m)
    w = list(s[start:start + m])
    k = rng.int(0, m - 2)
    w[k], w[k + 1] = w[k + 1], w[k]
    return {'s': s, 'u': ''.join(w)}


def uniform_pair(rng):
    # Every window is all a's, and u asks for a b at its end: no window matches.
    return {'s': 'a' * N, 'u': 'a' * 99999 + 'b'}
