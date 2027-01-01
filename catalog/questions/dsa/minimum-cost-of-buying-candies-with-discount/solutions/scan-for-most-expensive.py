def minimum_cost(cost: list[int]) -> int:
    n = len(cost)
    taken = [False] * n
    total = 0
    for i in range(n):
        # Scan the whole row for the most expensive candy still left.
        best = -1
        for j in range(n):
            if not taken[j] and (best == -1 or cost[j] > cost[best]):
                best = j
        taken[best] = True
        price = cost[best]
        spot = i % 3  # its place in the deal: 0 and 1 are paid for, 2 is free
        if spot != 2:
            total += price
    return total
