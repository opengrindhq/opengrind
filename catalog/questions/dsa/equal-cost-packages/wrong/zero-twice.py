def max_equal_packages(item_costs: list[int]) -> int:
    # Wrong on purpose: an item that costs the total is counted alone and again in a pair with a zero.
    counts: dict[int, int] = {}
    for cost in item_costs:
        counts[cost] = counts.get(cost, 0) + 1
    best = 0
    for target in range(0, 2 * max(item_costs) + 1):
        packages = counts.get(target, 0)
        for cost, copies in counts.items():
            partner = target - cost
            if partner == cost and cost != target:
                packages += copies // 2
            elif partner > cost and partner in counts:
                packages += min(copies, counts[partner])
        best = max(best, packages)
    return best
