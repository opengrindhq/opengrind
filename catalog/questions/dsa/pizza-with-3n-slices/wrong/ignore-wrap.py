def max_size_slices(slices: list[int]) -> int:
    # Wrong on purpose: solves the whole circle as one row, so the first and last slices may both be taken.
    picks = len(slices) // 3
    length = len(slices)
    best = [[0] + [-(10**18)] * picks for _ in range(length + 1)]
    for i in range(1, length + 1):
        for j in range(1, picks + 1):
            skip = best[i - 1][j]
            take = best[max(i - 2, 0)][j - 1] + slices[i - 1]
            best[i][j] = max(skip, take)
    return best[length][picks]
