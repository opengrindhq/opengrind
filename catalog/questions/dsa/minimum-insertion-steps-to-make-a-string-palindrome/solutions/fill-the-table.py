def min_insertions(s: str) -> int:
    n = len(s)
    # cost[i][j]: the fewest insertions that make s[i..j] a palindrome.
    cost = [[0] * n for _ in range(n)]
    for i in range(n - 2, -1, -1):
        for j in range(i + 1, n):
            if s[i] == s[j]:
                cost[i][j] = cost[i + 1][j - 1]
            else:
                cost[i][j] = 1 + min(cost[i + 1][j], cost[i][j - 1])
    return cost[0][n - 1]
