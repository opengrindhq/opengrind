def stone_game_v(stone_value: list[int]) -> int:
    n = len(stone_value)
    prefix = [0] * (n + 1)
    for i, value in enumerate(stone_value):
        prefix[i + 1] = prefix[i] + value
    # best[l][r]: the most Alice can score from stone l to stone r.
    best = [[0] * n for _ in range(n)]
    # left_top[l][k]: the largest (left sum + best[l][k2]) over cut points k2 from l to k.
    left_top = [[0] * n for _ in range(n)]
    # right_top[r][k + 1]: the largest (right sum + best[k2 + 1][r]) over cut points k2 from k to r - 1.
    right_top = [[0] * (n + 1) for _ in range(n)]
    for length in range(1, n + 1):
        for l in range(n - length + 1):
            r = l + length - 1
            if length > 1:
                total = prefix[r + 1] - prefix[l]
                # Cut points below `split` leave a lighter left part, and from `split` on it is at least half.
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
                candidates = []
                if split - 1 >= l:
                    candidates.append(left_top[l][split - 1])
                if split <= r - 1 and 2 * (prefix[split + 1] - prefix[l]) == total:
                    left_sum = prefix[split + 1] - prefix[l]
                    right_sum = total - left_sum
                    candidates.append(max(left_sum + best[l][split], right_sum + best[split + 1][r]))
                    first_heavier = split + 1
                else:
                    first_heavier = split
                if first_heavier <= r - 1:
                    candidates.append(right_top[r][first_heavier + 1])
                best[l][r] = max(candidates)
            score = prefix[r + 1] - prefix[l] + best[l][r]
            left_top[l][r] = score if r == l else max(left_top[l][r - 1], score)
            right_top[r][l] = max(right_top[r][l + 1], score)
    return best[0][n - 1]
