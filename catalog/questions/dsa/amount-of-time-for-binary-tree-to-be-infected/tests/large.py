"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def _values(rng):
    # Every node gets its own value, so the values are a shuffled run of whole numbers.
    vals = list(range(1, N + 1))
    rng.shuffle(vals)
    return vals


def _serialize(vals, left, right):
    # Level order: each node that is present lists its two children, with a null for a missing one.
    # Trailing nulls are dropped.
    out = [vals[0]]
    queue = [0]
    head = 0
    while head < len(queue):
        i = queue[head]
        head += 1
        for c in (left[i], right[i]):
            if c < 0:
                out.append(None)
            else:
                out.append(vals[c])
                queue.append(c)
    while out and out[-1] is None:
        out.pop()
    return out


def complete_tree(rng):
    vals = _values(rng)
    left = [2 * i + 1 if 2 * i + 1 < N else -1 for i in range(N)]
    right = [2 * i + 2 if 2 * i + 2 < N else -1 for i in range(N)]
    return {"root": _serialize(vals, left, right), "start": vals[rng.int(0, N - 1)]}


def left_chain(rng):
    # One node below another, all down the left side.
    vals = _values(rng)
    left = [i + 1 if i + 1 < N else -1 for i in range(N)]
    right = [-1] * N
    return {"root": _serialize(vals, left, right), "start": vals[rng.int(0, N - 1)]}


def random_tree(rng):
    # Each new node hangs off a random node that still has a free child slot.
    vals = _values(rng)
    left = [-1] * N
    right = [-1] * N
    open_slots = [0]
    for i in range(1, N):
        j = rng.int(0, len(open_slots) - 1)
        p = open_slots[j]
        if left[p] < 0:
            left[p] = i
        else:
            right[p] = i
        if right[p] >= 0:
            open_slots[j] = open_slots[-1]
            open_slots.pop()
        open_slots.append(i)
    return {"root": _serialize(vals, left, right), "start": vals[rng.int(0, N - 1)]}
