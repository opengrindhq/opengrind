def max_equal_packages(item_costs: list[int]) -> int:
    counts: dict[int, int] = {}
    for cost in item_costs:
        counts[cost] = counts.get(cost, 0) + 1
    best = 0
    for target in range(0, 2 * max(item_costs) + 1):
        packages = counts.get(target, 0)
        for x in counts:
            y = target - x
            if x > y or x == target or y == target:
                continue
            if x == y:
                packages += counts[x] // 2
            else:
                packages += min(counts[x], counts.get(y, 0))
        best = max(best, packages)
    return best
