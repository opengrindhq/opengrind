def minimum_cost(cost: list[int]) -> int:
    # Wrong on purpose: each deal is three neighbours in the order given, with the cheapest of them free.
    n = len(cost)
    total = 0
    for start in range(0, n, 3):
        group = list(range(start, min(start + 3, n)))
        paid = sorted(group, key=lambda i: cost[i], reverse=True)[:2]
        free = [i for i in group if i not in paid]
        saved = sum(cost[i] for i in free)
        due = sum(cost[i] for i in paid)
        total += due
    return total
