def min_paint_cost(costs: list[list[int]]) -> int:
    n, k = len(costs), len(costs[0])

    def walk(i: int, prev: int) -> int:
        # Tries every color for house i, then every painting of the houses after it.
        if i == n:
            return 0
        return min(costs[i][c] + walk(i + 1, c) for c in range(k) if c != prev)

    return walk(0, -1)
