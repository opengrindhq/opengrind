def minimum_cost(source, target, original, changed, cost):
    # Wrong on purpose: only single changes are used, never a chain of them.
    best = {}
    for x, y, z in zip(original, changed, cost):
        if (x, y) not in best or z < best[(x, y)]:
            best[(x, y)] = z
    total = 0
    for s, t in zip(source, target):
        if s == t:
            continue
        if (s, t) not in best:
            return -1
        total += best[(s, t)]
    return total
