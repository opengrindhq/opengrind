N = 100_000


def random_mix(rng):
    return {'nums': [rng.int(0, 10_000_000_000 // 10) for _ in range(N)], 'k': rng.int(1, 1_000_000_000)}


def sparse_evens(rng):
    nums = []
    for i in range(N):
        if i % 997 == 0:
            nums.append(2 * rng.int(0, 499_999_999))
        else:
            nums.append(2 * rng.int(0, 499_999_999) + 1)
    return {'nums': nums, 'k': 1_000_000_000}


def alternating(rng):
    nums = []
    for i in range(N):
        if i % 2 == 0:
            nums.append(2 * rng.int(0, 499_999_999) + 1)
        else:
            nums.append(2 * rng.int(0, 499_999_999))
    return {'nums': nums, 'k': 1_000_000_000}
