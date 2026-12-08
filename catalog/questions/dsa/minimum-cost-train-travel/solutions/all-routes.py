def min_cost(price: list[list[int]]) -> int:
    n = len(price)

    def cheapest_from(i: int) -> int:
        if i == n - 1:
            return 0
        return min(price[i][j] + cheapest_from(j) for j in range(i + 1, n))

    return cheapest_from(0)
