def price(machine, stock, cost, count):
    total = 0
    for j in range(len(machine)):
        missing = count * machine[j] - stock[j]
        if missing > 0:
            total += missing * cost[j]
    return total


def max_number_of_alloys(n, k, budget, composition, stock, cost):
    limit = max(stock) + budget + 1
    best = 0
    for i in range(k):
        low, high = 0, limit
        while high - low > 1:
            mid = (low + high) // 2
            total = price(composition[i], stock, cost, mid)
            if total <= budget:
                low = mid
            else:
                high = mid
        makes = low
        best = max(best, makes)
    return best
