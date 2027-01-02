def price(machine, stock, cost, count):
    total = 0
    for j in range(len(machine)):
        missing = count * machine[j] - stock[j]
        if missing > 0:
            total += missing * cost[j]
    return total


def max_number_of_alloys(n, k, budget, composition, stock, cost):
    best = 0
    for i in range(k):
        makes = 0
        while True:
            count = makes + 1
            total = price(composition[i], stock, cost, count)
            if total > budget:
                break
            makes = count
        best = max(best, makes)
    return best
