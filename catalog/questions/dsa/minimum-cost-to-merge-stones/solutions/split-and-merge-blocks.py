def merge_stones(stones: list[int], k: int) -> int:
    n = len(stones)
    if (n - 1) % (k - 1):
        return -1
    prefix = [0]
    for x in stones:
        prefix.append(prefix[-1] + x)
    # best[i][j]: the least cost to merge piles i to j as far as they go: to one pile, or to fewer than k.
    best = [[0] * n for _ in range(n)]
    for length in range(2, n + 1):
        piles_left = (length - 1) % (k - 1) + 1
        for i in range(n - length + 1):
            j = i + length - 1
            # The left part ends as one pile, the right part is merged on its own.
            splits = [best[i][m] + best[m + 1][j] for m in range(i, j, k - 1)]
            cheapest = min(splits)
            cost = cheapest
            if piles_left == 1:  # a last move joins the final k piles, and pays for every stone
                total = prefix[j + 1] - prefix[i]
                cost += total
            best[i][j] = cost
    return best[0][n - 1]
