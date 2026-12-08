# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.
N = 100000


def max_random(rng):
    # Shuffled positions, spread by 9999, so every value is distinct and at most 10^9.
    base = list(range(N))
    rng.shuffle(base)
    values = [1 + b * 9999 for b in base]
    entry = rng.int(0, N - 1)
    return {"values": values, "entry": entry}


def max_rising(rng):
    # Values climb by two each step, so the entry always has a larger value somewhere after it.
    entry = rng.int(0, N // 2)
    return {"values": [2 * i + 1 for i in range(N)], "entry": entry}


def max_value_limits(rng):
    # Shuffled positions counted down from 10^9, so the largest value is exactly 10^9.
    base = list(range(N))
    rng.shuffle(base)
    values = [1000000000 - b * 9999 for b in base]
    entry = rng.int(0, N - 1)
    return {"values": values, "entry": entry}
