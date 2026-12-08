# Generators for the large tests. Each takes the harness rng and returns the arguments by name.
N = 5000


def random_bits(rng):
    return {'arr': [rng.int(0, 1) for _ in range(N)]}


def alternating_bits(rng):
    # 0 1 0 1 at full length: many balanced subarrays, and no shortcut skips the scan.
    return {'arr': [i % 2 for i in range(N)]}


def half_split(rng):
    arr = [1] * (N // 2) + [0] * (N // 2)
    rng.shuffle(arr)
    return {'arr': arr}


def lopsided(rng):
    # Almost all ones, with three zeros at random places.
    arr = [1] * N
    for p in rng.sample(list(range(N)), 3):
        arr[p] = 0
    return {'arr': arr}
