def max_coins(nums: list[int]) -> int:
    # Pad both ends with a 1. Those two balloons never burst.
    values = [1] + nums + [1]
    size = len(values)
    # best[l][r]: the most coins from every balloon strictly between l and r, with l and r kept.
    best = [[0] * size for _ in range(size)]
    # by_right[r][l] is best[l][r], so the column for r can be read like a row.
    by_right = [[0] * size for _ in range(size)]
    for length in range(2, size):
        for left in range(size - length):
            right = left + length
            outer = values[left] * values[right]
            top = 0
            for mid in range(left + 1, right):
                before = best[left][mid]
                after = by_right[right][mid]
                burst = outer * values[mid]
                coins = before + burst + after
                if coins > top:
                    top = coins
            best[left][right] = top
            by_right[right][left] = top
    return best[0][size - 1]
