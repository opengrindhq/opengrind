N = 100000


def big_random(rng):
    vals = [x * 9000 for x in range(-50000, 50000)]
    rng.shuffle(vals)
    return {'nums': vals, 'k': rng.int(2, 99999)}


def big_rising(rng):
    # Values climb steadily, so the best window starts at the last valid position.
    return {'nums': [i * 7 - 300000 for i in range(N)], 'k': 50000}


def big_k_one(rng):
    # Every window has length 1, so the answer is the single largest value.
    vals = [x * 9999 for x in range(-50000, 50000)]
    rng.shuffle(vals)
    return {'nums': vals, 'k': 1}
