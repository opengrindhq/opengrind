def stone_game_v(stone_value: list[int]) -> int:
    n = len(stone_value)
    prefix = [0] * (n + 1)
    for i, value in enumerate(stone_value):
        prefix[i + 1] = prefix[i] + value
    # best[l][r]: the most Alice can still score when stones l to r are left.
    # The worth of a run is its total plus its best: what Alice gains by keeping it.
    best = [[0] * n for _ in range(n)]
    # left_top[l][r]: the largest worth of a run that starts at l and ends at r or before.
    left_top = [[0] * n for _ in range(n)]
    # right_top[r][l]: the largest worth of a run that ends at r and starts at l or after.
    right_top = [[0] * n for _ in range(n)]
    for i, value in enumerate(stone_value):
        left_top[i][i] = value
        right_top[i][i] = value
    for length in range(2, n + 1):
        for l in range(n - length + 1):
            r = l + length - 1
            total = prefix[r + 1] - prefix[l]
            # Cuts before `split` leave a lighter left part, and from `split` on it is at least half.
            lo, hi = l, r - 1
            while lo < hi:
                mid = (lo + hi) // 2
                if 2 * (prefix[mid + 1] - prefix[l]) >= total:
                    hi = mid
                else:
                    lo = mid + 1
            split = lo
            if 2 * (prefix[split + 1] - prefix[l]) < total:
                split = r
            # A worth is at least 1, so 0 means there is no such cut.
            keep_left = left_top[l][split - 1] if split > l else 0
            tie = 0
            first_heavier = split
            if split < r and 2 * (prefix[split + 1] - prefix[l]) == total:
                half = prefix[split + 1] - prefix[l]
                tie = half + max(best[l][split], best[split + 1][r])
                first_heavier = split + 1
            keep_right = right_top[r][first_heavier + 1] if first_heavier < r else 0
            most = max(keep_left, tie, keep_right)
            best[l][r] = most
            worth = total + most
            left_top[l][r] = max(left_top[l][r - 1], worth)
            right_top[r][l] = max(right_top[r][l + 1], worth)
    return best[0][n - 1]
