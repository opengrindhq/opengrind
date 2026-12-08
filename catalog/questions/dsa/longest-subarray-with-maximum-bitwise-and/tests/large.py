"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000
TOP = 1_000_000


def planted_run(rng):
    # Random values below the top, with one long run of the top value somewhere in the middle of the list.
    length = 37_000
    nums = [rng.int(1, TOP - 1) for _ in range(N)]
    start = rng.int(0, N - length)
    for i in range(start, start + length):
        nums[i] = TOP
    return {"nums": nums}


def all_top(rng):
    # Every number is the largest possible value: the whole list is the answer.
    return {"nums": [TOP] * N}


def random_values(rng):
    # Values spread over the full range: the top value shows up only a few times, scattered.
    return {"nums": [rng.int(1, TOP) for _ in range(N)]}
