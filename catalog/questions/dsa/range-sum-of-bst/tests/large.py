"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 20_000


def level_order(val, left, right):
    # Level order with null gaps, trailing nulls dropped.
    out = []
    queue = [0]
    head = 0
    while head < len(queue):
        i = queue[head]
        head += 1
        if i is None:
            out.append(None)
            continue
        out.append(val[i])
        queue.append(left[i] if left[i] != -1 else None)
        queue.append(right[i] if right[i] != -1 else None)
    while out and out[-1] is None:
        out.pop()
    return out


def chain_tree(rng):
    # A right-leaning chain: 1, 2, ..., 20,000, each the right child of the one before.
    arr = []
    for v in range(1, N + 1):
        arr.append(v)
        if v < N:
            arr.append(None)
    low = rng.int(1, 10_000)
    high = rng.int(low, N)
    return {"root": arr, "low": low, "high": high}


def random_tree(rng):
    # 20,000 distinct values inserted in random order into a binary search tree.
    values = list(range(1, 100_001))
    rng.shuffle(values)
    values = values[:N]
    val, left, right = [], [], []
    for v in values:
        val.append(v)
        left.append(-1)
        right.append(-1)
        new = len(val) - 1
        if new == 0:
            continue
        i = 0
        while True:
            if v < val[i]:
                if left[i] == -1:
                    left[i] = new
                    break
                i = left[i]
            else:
                if right[i] == -1:
                    right[i] = new
                    break
                i = right[i]
    low = rng.int(1, 50_000)
    high = rng.int(low, 100_000)
    return {"root": level_order(val, left, right), "low": low, "high": high}
