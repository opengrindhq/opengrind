"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

NAMES = ["ada", "ben", "cy", "dana", "eli", "fay", "gus", "hal", "ivy", "jo", "kai", "lena", "max", "nia", "oz", "pam", "quin", "rae", "sam", "tess"]
STATUSES = ["pending", "approved", "rejected"]
N = 100_000


def random_queue(rng):
    managers = [NAMES[rng.int(0, len(NAMES) - 1)] for _ in range(N)]
    statuses = [STATUSES[rng.int(0, 2)] for _ in range(N)]
    return {"managers": managers, "statuses": statuses}


def one_manager_pending(rng):
    # Every request is from the same manager and pending: one total, as large as it gets.
    return {"managers": ["ada"] * N, "statuses": ["pending"] * N}


def mostly_rejected(rng):
    # Only one request in the whole queue is pending, so almost every total is zero.
    managers = [NAMES[rng.int(0, len(NAMES) - 1)] for _ in range(N)]
    statuses = ["rejected"] * N
    statuses[rng.int(0, N - 1)] = "pending"
    return {"managers": managers, "statuses": statuses}
