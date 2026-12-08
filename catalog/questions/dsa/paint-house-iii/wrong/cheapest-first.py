def min_cost(houses: list[int], cost: list[list[int]], m: int, n: int, target: int) -> int:
    # Wrong on purpose: gives each unpainted house its cheapest colour, then checks the number of runs.
    total = 0
    row = []
    for i in range(m):
        if houses[i]:
            colour = houses[i]
        else:
            colour = min(range(1, n + 1), key=lambda c: cost[i][c - 1])
            total += cost[i][colour - 1]
        row.append(colour)
    runs = sum(1 for i in range(m) if i == 0 or row[i] != row[i - 1])
    return total if runs == target else -1
