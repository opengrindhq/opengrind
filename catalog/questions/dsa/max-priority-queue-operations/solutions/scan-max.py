def max_priority_queue_pops(kinds: list[int], values: list[int]) -> list[int]:
    pool = []
    out = []
    for kind, x in zip(kinds, values):
        if kind == 1:
            pool.append(x)
        elif not pool:
            out.append(-1)
        else:
            best = max(range(len(pool)), key=lambda i: pool[i])
            out.append(pool[best])
            pool[best] = pool[-1]
            pool.pop()
    return out
