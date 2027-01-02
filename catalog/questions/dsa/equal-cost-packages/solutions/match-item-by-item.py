def max_equal_packages(item_costs: list[int]) -> int:
    n = len(item_costs)
    best = 0
    for target in range(0, 2 * max(item_costs) + 1):
        package_of = [0] * n  # 0 means the item is in no package yet
        packages = 0
        for i in range(n):
            if package_of[i] > 0 or item_costs[i] > target:
                continue
            if item_costs[i] == target:
                packages += 1
                package_of[i] = packages
                continue
            for j in range(i + 1, n):
                # an item that costs the whole total is a package alone
                if package_of[j] == 0 and item_costs[j] != target and item_costs[i] + item_costs[j] == target:
                    packages += 1
                    package_of[i] = packages
                    package_of[j] = packages
                    break
        best = max(best, packages)
    return best
