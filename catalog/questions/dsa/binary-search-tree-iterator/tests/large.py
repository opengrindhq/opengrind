"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LIMIT = 1_000_000


def _level_order(values):
    # values sorted ascending; build a balanced tree, then write it level by level. A node that is present
    # gives two slots (its children, or null); a null gives no slots, and trailing nulls are dropped.
    def build(lo, hi):
        if lo > hi:
            return None
        mid = (lo + hi) // 2
        return [values[mid], build(lo, mid - 1), build(mid + 1, hi)]

    out = []
    queue = [build(0, len(values) - 1)]
    i = 0
    while i < len(queue):
        node = queue[i]
        i += 1
        if node is None:
            out.append(None)
        else:
            out.append(node[0])
            queue.append(node[1])
            queue.append(node[2])
    while out and out[-1] is None:
        out.pop()
    return out


def _mixed_calls(rng, steps, next_share):
    # next and has_next in a random mix; next is only called while values remain.
    calls, inputs = ["BSTIterator"], [None]
    left = N
    for _ in range(steps):
        if left > 0 and rng.int(1, 100) <= next_share:
            calls.append("next")
            left -= 1
        else:
            calls.append("has_next")
        inputs.append([])
    return calls, inputs


def large_mixed(rng):
    values = sorted(rng.sample(range(0, LIMIT + 1), N))
    calls, inputs = _mixed_calls(rng, 90_000, 70)
    inputs[0] = [_level_order(values)]
    return {"calls": calls, "inputs": inputs}


def large_alternating(rng):
    # Values run from 0 to 10^6 with both ends present; has_next and next alternate, 100,000 calls in all.
    values = sorted(rng.sample(range(1, LIMIT), N - 2) + [0, LIMIT])
    calls, inputs = ["BSTIterator"], [[_level_order(values)]]
    for _ in range(50_000):
        calls.append("has_next")
        inputs.append([])
        calls.append("next")
        inputs.append([])
    return {"calls": calls, "inputs": inputs}
