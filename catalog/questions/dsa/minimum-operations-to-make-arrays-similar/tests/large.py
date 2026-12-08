"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here. Each target is made
by applying random moves to nums and shuffling, so the arrays are always similar."""

N = 100_000
LIMIT = 1_000_000
MOVES = 300_000


def random_values(rng):
    nums = [rng.int(1, LIMIT) for _ in range(N)]
    target = list(nums)
    for _ in range(MOVES):
        i = rng.int(0, N - 1)
        j = rng.int(0, N - 1)
        if i != j and target[i] + 2 <= LIMIT and target[j] - 2 >= 1:
            target[i] += 2
            target[j] -= 2
    rng.shuffle(target)
    return {"nums": nums, "target": target}


def edge_values(rng):
    choices = [1, 2, LIMIT - 1, LIMIT]
    nums = [choices[rng.int(0, 3)] for _ in range(N)]
    target = list(nums)
    for _ in range(MOVES):
        i = rng.int(0, N - 1)
        j = rng.int(0, N - 1)
        if i != j and target[i] + 2 <= LIMIT and target[j] - 2 >= 1:
            target[i] += 2
            target[j] -= 2
    rng.shuffle(target)
    return {"nums": nums, "target": target}


def skewed(rng):
    nums = [LIMIT if rng.int(0, 99) == 0 else 2 for _ in range(N)]
    target = list(nums)
    for _ in range(MOVES):
        i = rng.int(0, N - 1)
        j = rng.int(0, N - 1)
        if i != j and target[i] + 2 <= LIMIT and target[j] - 2 >= 1:
            target[i] += 2
            target[j] -= 2
    rng.shuffle(target)
    return {"nums": nums, "target": target}
