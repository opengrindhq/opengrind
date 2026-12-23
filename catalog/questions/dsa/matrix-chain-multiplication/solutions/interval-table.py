def min_multiplications(dims: list[int]) -> int:
    count = len(dims) - 1  # number of matrices in the chain
    # best[i][j]: the cheapest way to multiply matrices i through j. One matrix alone costs 0.
    best = [[0] * count for _ in range(count)]
    for span in range(2, count + 1):
        for i in range(count - span + 1):
            j = i + span - 1
            cheapest = float("inf")
            for k in range(i, j):
                # The last join comes after matrix k. The two sides share the size dims[k + 1].
                before = best[i][k]
                after = best[k + 1][j]
                rows = dims[i]
                shared = dims[k + 1]
                cols = dims[j + 1]
                join = rows * shared * cols
                total = before + after + join
                cheapest = min(cheapest, total)
            best[i][j] = cheapest
    return best[0][count - 1]
