def min_multiplications(dims: list[int]) -> int:
    count = len(dims) - 1  # number of matrices in the chain
    best = [[0] * count for _ in range(count)]
    for span in range(2, count + 1):
        for i in range(count - span + 1):
            j = i + span - 1
            # Split the block after matrix k. The left part ends with dims[k + 1] columns.
            best[i][j] = min(
                best[i][k] + best[k + 1][j] + dims[i] * dims[k + 1] * dims[j + 1]
                for k in range(i, j)
            )
    return best[0][count - 1]
