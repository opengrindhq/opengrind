def cost_to(x: int, mask: int) -> int:
    # The smallest raise that makes x contain every bit of mask.
    if (x & mask) == mask:
        return 0
    for p in range(31):
        if (x >> p) & 1:
            continue
        high = mask >> (p + 1)
        if ((x >> (p + 1)) & high) != high:
            continue
        y = ((x >> (p + 1)) << (p + 1)) | (1 << p) | (mask & ((1 << p) - 1))
        return y - x
    return 0


def max_budgeted_and(capacities: list[int], deployment_size: int, budget: int) -> int:
    answer = 0
    for bit in range(30, -1, -1):
        candidate = answer | (1 << bit)
        costs = sorted(cost_to(x, candidate) for x in capacities)
        if sum(costs[:deployment_size]) <= budget:
            answer = candidate
    return answer
