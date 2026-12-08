N = 100000


def permutation_row(rng):
    # Every value from 0 to N minus 1 exactly once, in random order: the MEX is N, the largest answer.
    arr = list(range(N))
    rng.shuffle(arr)
    return {'arr': arr}


def random_row(rng):
    # Random values across the whole range; with this many values the MEX is almost always 0.
    return {'arr': [rng.int(0, 1000000000) for _ in range(N)]}


def gap_row(rng):
    # Values 0 to N except 40000, in random order: the MEX is 40000 and nothing later fills that gap.
    arr = [v for v in range(N + 1) if v != 40000]
    rng.shuffle(arr)
    return {'arr': arr}
