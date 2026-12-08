# Generators for the large tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns the arguments by name.
N = 100_000


def random_tree(rng):
    # Level order with random gaps: each node has a left and a right child about 70% of the time.
    out = [rng.int(-10_000, 10_000)]
    count = 1
    pending = 1
    while count < N and pending > 0:
        pending -= 1
        for _ in range(2):
            if count < N and rng.int(0, 9) < 7:
                out.append(rng.int(-10_000, 10_000))
                count += 1
                pending += 1
            else:
                out.append(None)
    while out and out[-1] is None:
        out.pop()
    return {'root': out}


def left_chain(rng):
    # One line of left children, 100,000 nodes deep: the most skewed shape allowed.
    out = [rng.int(-10_000, 10_000)]
    for _ in range(N - 1):
        out.append(rng.int(-10_000, 10_000))
        out.append(None)
    while out and out[-1] is None:
        out.pop()
    return {'root': out}


def complete_tree(rng):
    # Every level full except possibly the last, the shape of a heap: no gaps at all.
    return {'root': [rng.int(-10_000, 10_000) for _ in range(N)]}
