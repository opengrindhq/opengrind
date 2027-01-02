def max_equal_packages(item_costs: list[int]) -> int:
    counts: dict[int, int] = {}
    for cost in item_costs:
        counts[cost] = counts.get(cost, 0) + 1
    best = 0
    for target in range(0, 2 * max(item_costs) + 1):
        # the costs that make a package: alone, or as the smaller side of a pair that exists
        starts = [c for c in counts if c == target or (0 < c <= target - c and target - c in counts)]
        packages = 0
        for cost in starts:
            partner = target - cost
            if partner == 0:
                made = counts[cost]  # each one is a package alone
            elif partner == cost:
                made = counts[cost] // 2
            else:
                made = min(counts[cost], counts[partner])
            packages += made
        best = max(best, packages)
    return best
