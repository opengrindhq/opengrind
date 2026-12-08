"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def _terms(rng, count):
    out = []
    for _ in range(count):
        sign = '+' if rng.int(0, 1) == 0 else '-'
        out.append(sign + chr(97 + rng.int(0, 25)))
    return out


def _join(terms):
    text = ''.join(terms)
    return text[1:] if text.startswith('+') else text


def flat_same(rng):
    terms = _terms(rng, 500)
    shuffled = list(terms)
    rng.shuffle(shuffled)
    return {'s1': _join(terms), 's2': _join(shuffled)}


def flat_changed(rng):
    terms = _terms(rng, 500)
    changed = list(terms)
    i = rng.int(0, 499)
    sign = changed[i][0]
    old = ord(changed[i][1]) - 97
    changed[i] = sign + chr(97 + (old + 1) % 26)
    rng.shuffle(changed)
    return {'s1': _join(terms), 's2': _join(changed)}


def deep_nest(rng):
    # 333 minus signs in front of nested brackets: an odd count, so the answer is -a.
    return {'s1': '-(' * 333 + 'a' + ')' * 333, 's2': '-a'}
