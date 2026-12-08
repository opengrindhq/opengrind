def max_number_of_alloys(n, k, budget, composition, stock, cost):
    # Wrong on purpose: stock above the need is counted as a refund.
    def affordable(machine, count):
        return sum((count * machine[j] - stock[j]) * cost[j] for j in range(n)) <= budget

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
