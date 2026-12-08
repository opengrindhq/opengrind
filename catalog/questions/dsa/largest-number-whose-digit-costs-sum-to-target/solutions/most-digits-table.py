def largest_number(cost: list[int], target: int) -> str:
    # most[t]: the most digits whose costs add up to exactly t, or -1 when no digits do.
    most = [-1] * (target + 1)
    most[0] = 0
    for t in range(1, target + 1):
        for d in range(1, 10):
            c = cost[d - 1]
            if c <= t and most[t - c] >= 0:
                most[t] = max(most[t], most[t - c] + 1)
    if most[target] < 0:
        return "0"
    # Rebuild from the front: take the largest digit that still leaves the full count for the rest.
    out = []
    t = target
    while t > 0:
        for d in range(9, 0, -1):
            c = cost[d - 1]
            if c <= t and most[t - c] >= 0 and most[t - c] == most[t] - 1:
                out.append(str(d))
                t -= c
                break
    return "".join(out)
