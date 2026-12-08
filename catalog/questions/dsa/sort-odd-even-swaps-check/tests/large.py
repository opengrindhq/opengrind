# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 10000


def interleave_row(rng):
    # Random values, then a random interleaving of their sorted odd and sorted even values: always sortable.
    vals = [rng.int(0, 1000000000) for _ in range(N)]
    s = sorted(vals)
    evens = [x for x in s if x % 2 == 0]
    odds = [x for x in s if x % 2 == 1]
    flags = [0] * len(evens) + [1] * len(odds)
    rng.shuffle(flags)
    arr = []
    ei = 0
    oi = 0
    for f in flags:
        if f == 0:
            arr.append(evens[ei])
            ei += 1
        else:
            arr.append(odds[oi])
            oi += 1
    return {'arr': arr}


def random_row(rng):
    return {'arr': [rng.int(0, 1000000000) for _ in range(N)]}


def increasing_row(rng):
    # Strictly increasing values up to just under the limit: already sorted.
    return {'arr': [i * 100000 for i in range(N)]}
