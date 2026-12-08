def min_score_triangulation(values: list[int]) -> int:
    def cheapest(i: int, j: int) -> int:
        if j - i < 2:
            return 0
        return min(cheapest(i, k) + cheapest(k, j) + values[i] * values[k] * values[j] for k in range(i + 1, j))

    return cheapest(0, len(values) - 1)
