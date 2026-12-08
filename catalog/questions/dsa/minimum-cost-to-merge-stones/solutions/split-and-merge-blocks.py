def merge_stones(stones: list[int], k: int) -> int:
    n = len(stones)
    if (n - 1) % (k - 1):
        return -1
    prefix = [0]
    for x in stones:
        prefix.append(prefix[-1] + x)
    # best[i][j]: the least cost to merge piles i to j, when that stretch is long enough to end as one pile.
    best = [[0] * n for _ in range(n)]
    for length in range(2, n + 1):
        for i in range(n - length + 1):
            j = i + length - 1
            # The left part ends as one pile, the right part is merged on its own.
            best[i][j] = min(best[i][m] + best[m + 1][j] for m in range(i, j, k - 1))
            if (length - 1) % (k - 1) == 0:
                best[i][j] += prefix[j + 1] - prefix[i]
    return best[0][n - 1]
