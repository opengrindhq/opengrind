def min_length(s: str, num_ops: int) -> int:
    n = len(s)
    # ones[x] and zeros[x] count the ones and zeros among the first x characters.
    ones = [0]
    zeros = [0]
    for ch in s:
        ones.append(ones[-1] + (ch == "1"))
        zeros.append(zeros[-1] + (ch == "0"))
    # mismatch[p][x] counts the characters among the first x that differ from p.
    mismatch = [ones, zeros]

    def fewest_flips(limit: int) -> int:
        # score[p][j] is the best cost for the first j characters, ending in a piece of 1 - p, minus mismatch[p][j].
        score = [[0], [0]]
        cost = [0, 0]
        for x in range(1, n + 1):
            lo = max(0, x - limit)
            cost = [min(score[0][lo:x]) + mismatch[0][x], min(score[1][lo:x]) + mismatch[1][x]]
            score[0].append(cost[1] - mismatch[0][x])
            score[1].append(cost[0] - mismatch[1][x])
        return min(cost)

    lo, hi = 1, n
    while lo < hi:
        mid = (lo + hi) // 2
        if fewest_flips(mid) <= num_ops:
            hi = mid
        else:
            lo = mid + 1
    return lo
