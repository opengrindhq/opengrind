from bisect import bisect_right


def assign_tickets(prices: list[int], budgets: list[int]) -> list[int]:
    order = sorted(prices)
    n = len(order)
    # Slot k stands for order[k - 1]; slot 0 means no unsold ticket is at or below it.
    parent = list(range(n + 1))

    def find(x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    result = []
    for budget in budgets:
        slot = find(bisect_right(order, budget))
        if slot == 0:
            result.append(-1)
        else:
            result.append(order[slot - 1])
            parent[slot] = slot - 1
    return result
