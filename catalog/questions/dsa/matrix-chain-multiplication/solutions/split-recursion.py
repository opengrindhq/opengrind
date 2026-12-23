def min_multiplications(dims: list[int]) -> int:
    def cost(i: int, j: int) -> int:
        # Cheapest way to multiply matrices i through j, counted from 0.
        if i == j:
            return 0
        cheapest = float("inf")
        for k in range(i, j):
            # The last join comes after matrix k. The two sides share the size dims[k + 1].
            before = cost(i, k)
            after = cost(k + 1, j)
            rows = dims[i]
            shared = dims[k + 1]
            cols = dims[j + 1]
            join = rows * shared * cols
            total = before + after + join
            cheapest = min(cheapest, total)
        return cheapest

    least = cost(0, len(dims) - 2)
    return least
