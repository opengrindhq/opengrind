# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.
N = 30000
Q = 200000
Q_MIX = 8000


def random_mix(rng):
    nums = [rng.int(1, 1000000) for _ in range(N)]
    ops = []
    for _ in range(Q_MIX):
        if rng.int(1, 3) == 1:
            ops.append([2, rng.int(1, N), rng.int(1, 1000000)])
        else:
            i = rng.int(1, N)
            j = rng.int(i, N)
            ops.append([1, i, j])
    return {"nums": nums, "ops": ops}


def permutation_queries(rng):
    nums = list(range(1, N + 1))
    rng.shuffle(nums)
    ops = []
    for _ in range(Q_MIX):
        i = rng.int(1, N)
        j = rng.int(i, N)
        ops.append([1, i, j])
    return {"nums": nums, "ops": ops}


def limit_values(rng):
    # Every value starts at the limit; updates flip cells between 1 and 10^6, and queries end at the last position.
    nums = [1000000] * N
    ops = []
    for k in range(Q):
        if k % 2 == 0:
            ops.append([2, rng.int(1, N), 1000000 if rng.int(0, 1) == 0 else 1])
        else:
            ops.append([1, rng.int(1, 10), N])
    return {"nums": nums, "ops": ops}
