"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def long_valid(rng):
    name = ''.join(chr(97 + rng.int(0, 25)) for _ in range(99988))
    return {'email': name + '@example.com'}


def random_mixed(rng):
    return {'email': ''.join('ab.@'[rng.int(0, 3)] for _ in range(100000))}


def long_two_ats(rng):
    first = ''.join(chr(97 + rng.int(0, 25)) for _ in range(50000))
    second = ''.join(chr(97 + rng.int(0, 25)) for _ in range(49994))
    return {'email': first + '@' + second + '@x.yz'}
