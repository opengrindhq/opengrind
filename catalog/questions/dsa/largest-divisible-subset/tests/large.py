"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_distinct(rng):
    values = set()
    while len(values) < 1000:
        values.add(rng.int(1, 2 * 10**9))
    nums = sorted(values)
    rng.shuffle(nums)
    return {"nums": nums}


def powers_of_two(rng):
    nums = [2 ** k for k in range(31)]
    rng.shuffle(nums)
    return {"nums": nums}


def smooth_numbers(rng):
    pool = []
    a = 1
    while a <= 2 * 10**9:
        b = a
        while b <= 2 * 10**9:
            c = b
            while c <= 2 * 10**9:
                pool.append(c)
                c *= 5
            b *= 3
        a *= 2
    nums = rng.sample(pool, 1000)
    rng.shuffle(nums)
    return {"nums": nums}
