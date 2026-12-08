"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000
MAX_VALUE = 1000


def random_1000(rng):
    # Each node that comes off the queue gets a left and a right child with a fair chance, until N nodes.
    vals = [rng.int(0, MAX_VALUE) for _ in range(N)]
    arr = [vals[0]]
    queue = [vals[0]]
    made = 1
    k = 0
    while k < len(queue):
        k += 1
        for _ in range(2):
            if made < N and rng.int(0, 2) > 0:
                arr.append(vals[made])
                queue.append(vals[made])
                made += 1
            else:
                arr.append(None)
    while arr[-1] is None:
        arr.pop()
    return {"root": arr}


def balanced_1000(rng):
    return {"root": [rng.int(0, MAX_VALUE) for _ in range(N)]}


def skewed_1000(rng):
    vals = [rng.int(0, MAX_VALUE) for _ in range(N)]
    arr = [vals[0]]
    for v in vals[1:]:
        arr += [None, v]
    return {"root": arr}
