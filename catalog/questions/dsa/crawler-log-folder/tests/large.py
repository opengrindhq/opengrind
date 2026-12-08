"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 1000


def deep_dive(rng):
    # Every move goes one folder deeper, so the answer is the largest possible.
    logs = []
    for _ in range(N):
        logs.append("a/")
    return {"logs": logs}


def random_walk(rng):
    logs = []
    for _ in range(N):
        op = rng.int(0, 2)
        if op == 0:
            logs.append("../")
        elif op == 1:
            logs.append("./")
        else:
            logs.append("f" + str(rng.int(0, 99)) + "/")
    return {"logs": logs}


def balanced_long(rng):
    # Goes 500 folders down, then 500 folders back up, so the answer is zero.
    logs = []
    for _ in range(500):
        logs.append("x/")
    for _ in range(500):
        logs.append("../")
    return {"logs": logs}
