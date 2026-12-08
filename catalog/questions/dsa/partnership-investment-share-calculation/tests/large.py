# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Every input is built so the answer is a whole number and the total profit stays at most 10^9.


def big_one(rng):
    # Partners at the top of the range, with a profit that splits into whole shares.
    a = rng.int(500000, 1000000)
    b = rng.int(500000, 1000000)
    x = rng.int(500000, 1000000)
    w = 2 * a + 2 * b + x
    k = rng.int(1, 1000000000 // w)
    return {'a': a, 'b': b, 'total_profit': k * w, 'c_share': k * x}


def big_two(rng):
    # Small amounts with a large multiplier, so the profit is still large.
    a = rng.int(1, 1000)
    b = rng.int(1, 1000)
    x = rng.int(1, 1000)
    w = 2 * a + 2 * b + x
    k = rng.int(1, 1000000000 // w)
    return {'a': a, 'b': b, 'total_profit': k * w, 'c_share': k * x}


def big_three(rng):
    # Full range for every amount.
    a = rng.int(1, 1000000)
    b = rng.int(1, 1000000)
    x = rng.int(1, 1000000)
    w = 2 * a + 2 * b + x
    k = rng.int(1, 1000000000 // w)
    return {'a': a, 'b': b, 'total_profit': k * w, 'c_share': k * x}
