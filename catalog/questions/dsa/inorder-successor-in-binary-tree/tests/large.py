N = 100000

# Values are distinct: each node gets 1 + k * 9000 for a shuffled k in 0..N-1, so they stay at most 10^9.
def _values(rng):
    order = list(range(N))
    rng.shuffle(order)
    return [1 + x * 9000 for x in order]

# Level order with null gaps, as the harness reads it. kids[i] is [left, right] node index, or -1.
def _serialize(vals, kids):
    out = []
    queue = [0]
    head = 0
    while head < len(queue):
        i = queue[head]
        head += 1
        if i < 0:
            out.append(None)
        else:
            out.append(vals[i])
            queue.append(kids[i][0])
            queue.append(kids[i][1])
    while out and out[-1] is None:
        out.pop()
    return out

def _empty_kids():
    return [[-1, -1] for _ in range(N)]

def _complete_kids():
    kids = _empty_kids()
    for i in range(N):
        if 2 * i + 1 < N:
            kids[i][0] = 2 * i + 1
        if 2 * i + 2 < N:
            kids[i][1] = 2 * i + 2
    return kids

def _chain_kids():
    kids = _empty_kids()
    for i in range(N - 1):
        kids[i][0] = i + 1
    return kids

# Each new node goes under a random node that still has a free side.
def _random_kids(rng):
    kids = _empty_kids()
    slots = [0]
    for i in range(1, N):
        j = rng.int(0, len(slots) - 1)
        p = slots[j]
        side = rng.int(0, 1)
        if kids[p][side] != -1:
            side = 1 - side
        kids[p][side] = i
        if kids[p][0] != -1 and kids[p][1] != -1:
            slots[j] = slots[-1]
            slots.pop()
        slots.append(i)
    return kids

def _target(rng, vals):
    return vals[rng.int(0, N - 1)]

def random_tree(rng):
    vals = _values(rng)
    kids = _random_kids(rng)
    return {'root': _serialize(vals, kids), 'target': _target(rng, vals)}

def full_tree(rng):
    vals = _values(rng)
    kids = _complete_kids()
    return {'root': _serialize(vals, kids), 'target': _target(rng, vals)}

def deep_chain(rng):
    vals = _values(rng)
    kids = _chain_kids()
    return {'root': _serialize(vals, kids), 'target': _target(rng, vals)}
