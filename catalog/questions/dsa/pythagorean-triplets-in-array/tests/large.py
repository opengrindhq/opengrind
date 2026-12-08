N = 2000


def random_row(rng):
    return {'nums': [rng.int(1, 10000) for _ in range(N)]}


def triple_rich(rng):
    # Scaled 3-4-5 triples, so many triplets exist and every value is at most 10000.
    ks = rng.sample(list(range(1, 2001)), 600)
    nums = []
    for k in ks:
        nums += [3 * k, 4 * k, 5 * k]
    rng.shuffle(nums)
    return {'nums': nums}


def flat_row(rng):
    return {'nums': [10000] * N}
