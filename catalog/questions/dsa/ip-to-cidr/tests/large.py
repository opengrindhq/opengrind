"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

TOP = 4294967296


def to_ip(value):
    return f'{value >> 24}.{(value >> 16) & 255}.{(value >> 8) & 255}.{value & 255}'


def random_range(rng):
    n = rng.int(1, TOP)
    start = rng.int(0, TOP - n)
    return {'start': to_ip(start), 'n': n}


def large_full(rng):
    return {'start': '0.0.0.0', 'n': TOP - 1}


def large_tail(rng):
    n = 1_000_000_000
    start = TOP - n - rng.int(0, 1000)
    return {'start': to_ip(start), 'n': n}
