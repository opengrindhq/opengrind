N = 100_000


def _name(rng, lo, hi):
    upper = 'ABCDEFGHIJKLMNOPQRSTUVWXYZ'
    lower = 'abcdefghijklmnopqrstuvwxyz'
    size = rng.int(lo, hi)
    out = upper[rng.int(0, 25)]
    for _ in range(size - 1):
        out += lower[rng.int(0, 25)]
    return out


def _word(k):
    # Four lowercase letters encoding k in base 26, so string order matches numeric order.
    out = []
    for _ in range(4):
        out.append(chr(97 + k % 26))
        k //= 26
    return ''.join(reversed(out))


def small_random_people(rng):
    return {'people': [[_name(rng, 1, 2), _name(rng, 1, 2)] for _ in range(200)]}


def large_random(rng):
    return {'people': [[_name(rng, 1, 3), _name(rng, 1, 3)] for _ in range(N)]}


def large_shared_first(rng):
    # Every first name is the same, so the last names alone decide the order.
    return {'people': [['Sam', _name(rng, 1, 8)] for _ in range(N)]}


def large_descending(rng):
    # First names fall steadily from the top of the range, so the whole list must be reversed.
    return {'people': [[_word(N - 1 - i), 'Ng'] for i in range(N)]}
