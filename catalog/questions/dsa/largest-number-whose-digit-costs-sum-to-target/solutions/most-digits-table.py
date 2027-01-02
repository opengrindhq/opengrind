def largest_number(cost: list[int], target: int) -> str:
    # most[t]: the most digits whose costs add up to exactly t, or -1 for an impossible total.
    most = [-1] * (target + 1)
    most[0] = 0
    for t in range(1, target + 1):
        best = -1
        for d in range(1, 10):
            c = cost[d - 1]
            if c <= t and most[t - c] >= 0:
                best = max(best, most[t - c] + 1)
        most[t] = best
    if most[target] < 0:
        return "0"
    # Paint from the left: the largest digit that leaves a total with exactly one digit fewer.
    out = []
    left = target
    while left > 0:
        for d in range(9, 0, -1):
            c = cost[d - 1]
            if c <= left and most[left - c] >= 0 and most[left - c] == most[left] - 1:
                out.append(str(d))
                left -= c
                break
    return "".join(out)
