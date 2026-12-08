def min_multiplications(dims: list[int]) -> int:
    def cost(i: int, j: int) -> int:
        # Cheapest way to multiply matrices i through j, counted from 0.
        if i == j:
            return 0
        return min(
            cost(i, k) + cost(k + 1, j) + dims[i] * dims[k + 1] * dims[j + 1]
            for k in range(i, j)
        )

    return cost(0, len(dims) - 2)
