def max_number_of_alloys(n, k, budget, composition, stock, cost):
    def affordable(machine, count):
        total = 0
        for j in range(n):
            missing = count * machine[j] - stock[j]
            if missing > 0:
                total += missing * cost[j]
                if total > budget:
                    return False
        return True

    top = max(stock)
    best = 0
    for machine in composition:
        low, high = 0, top + budget + 1
        while high - low > 1:
            mid = (low + high) // 2
            if affordable(machine, mid):
                low = mid
            else:
                high = mid
        best = max(best, low)
    return best
