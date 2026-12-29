def min_smoke(colors: list[int]) -> int:
    n = len(colors)
    # prefix[i]: the plain sum of the first i colors.
    prefix = [0] * (n + 1)
    for p in range(n):
        prefix[p + 1] = prefix[p] + colors[p]
    # best[i][j]: the least smoke to merge potions i through j into one. A potion alone makes none.
    best = [[0] * n for _ in range(n)]
    for length in range(2, n + 1):
        for i in range(n - length + 1):
            j = i + length - 1
            cheapest = float("inf")
            for k in range(i, j):
                # The last merge comes after potion k. Each side is one potion by then.
                before = best[i][k]
                after = best[k + 1][j]
                left = (prefix[k + 1] - prefix[i]) % 100
                right = (prefix[j + 1] - prefix[k + 1]) % 100
                merge = left * right
                total = before + after + merge
                cheapest = min(cheapest, total)
            best[i][j] = cheapest
    return best[0][n - 1]
