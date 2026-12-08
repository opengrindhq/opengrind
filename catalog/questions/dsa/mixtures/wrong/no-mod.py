def min_smoke(colors: list[int]) -> int:
    # Wrong on purpose: a block's color is its plain sum, never wrapped to 0 to 99.
    n = len(colors)
    prefix = [0] * (n + 1)
    for i, c in enumerate(colors):
        prefix[i + 1] = prefix[i] + c

    def color(i, j):
        return prefix[j + 1] - prefix[i]

    best = [[0] * n for _ in range(n)]
    for length in range(2, n + 1):
        for i in range(n - length + 1):
            j = i + length - 1
            best[i][j] = min(
                best[i][k] + best[k + 1][j] + color(i, k) * color(k + 1, j)
                for k in range(i, j)
            )
    return best[0][n - 1]
