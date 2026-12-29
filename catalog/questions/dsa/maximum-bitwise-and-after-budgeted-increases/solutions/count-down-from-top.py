def cost_to(x: int, mask: int) -> int:
    # The smallest raise that makes x contain every bit of mask.
    y = x  # x after its raise
    if (y & mask) == mask:
        cost = 0
        return cost
    for p in range(31):
        if (x >> p) & 1:
            continue  # already a one, so it can't turn on
        high = mask >> (p + 1)
        if ((x >> (p + 1)) & high) != high:
            continue  # a bit further left is missing, and those stay as they are
        # Keep x above p, turn p on, and copy mask below it.
        y = ((x >> (p + 1)) << (p + 1)) | (1 << p) | (mask & ((1 << p) - 1))
        cost = y - x
        return cost
    return 0


def max_budgeted_and(capacities: list[int], deployment_size: int, budget: int) -> int:
    top = max(capacities) + budget  # no raise can get past this
    for target in range(top, -1, -1):
        costs = []
        for x in capacities:
            costs.append(cost_to(x, target))
        cheapest = sorted(costs)[:deployment_size]
        total = sum(cheapest)
        if total <= budget:
            return target
    return 0
