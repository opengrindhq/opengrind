"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000
LOW, HIGH = -2**31, 2**31 - 1


def _serialize(values, left, right):
    # Level order with null for every missing child, and trailing nulls dropped. Index -1 means no node.
    out = []
    queue = [0]
    head = 0
    while head < len(queue):
        i = queue[head]
        head += 1
        if i < 0:
            out.append(None)
            continue
        out.append(values[i])
        queue.append(left[i])
        queue.append(right[i])
    while out and out[-1] is None:
        out.pop()
    return out


def _distinct_keys(rng):
    keys = set()
    while len(keys) < N:
        keys.add(rng.int(LOW, HIGH))
    return sorted(keys)


def _random_tree(rng):
    # Insert the keys in random order, so the tree stays fairly shallow and balanced.
    keys = _distinct_keys(rng)
    rng.shuffle(keys)
    values = keys
    left = [-1] * N
    right = [-1] * N
    for i in range(1, N):
        cur = 0
        while True:
            if values[i] < values[cur]:
                if left[cur] < 0:
                    left[cur] = i
                    break
                cur = left[cur]
            else:
                if right[cur] < 0:
                    right[cur] = i
                    break
                cur = right[cur]
    return values, left, right


def random_valid(rng):
    values, left, right = _random_tree(rng)
    return {"root": _serialize(values, left, right)}


def random_broken(rng):
    values, left, right = _random_tree(rng)
    # Swap the root's value with a child's value: that child now sits on the wrong side of the root.
    child = left[0] if left[0] >= 0 else right[0]
    values[0], values[child] = values[child], values[0]
    return {"root": _serialize(values, left, right)}


def chain_valid(rng):
    # A straight chain of 10,000 nodes going right, with increasing values: valid, and as deep as it can be.
    values = _distinct_keys(rng)
    left = [-1] * N
    right = [i + 1 if i + 1 < N else -1 for i in range(N)]
    return {"root": _serialize(values, left, right)}
