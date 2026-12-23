def min_insertions(s: str) -> int:
    n = len(s)
    # cost[i][j]: the fewest insertions that make s[i..j] a palindrome. One letter, or none, stays 0.
    cost = [[0] * n for _ in range(n)]
    for i in range(n - 2, -1, -1):
        first = s[i]
        for j in range(i + 1, n):
            last = s[j]
            inside, below, left = cost[i + 1][j - 1], cost[i + 1][j], cost[i][j - 1]
            if first == last:
                # The ends are partners: only the piece between them needs work.
                cost[i][j] = inside
            else:
                # Insert a partner for the first letter (below) or for the last (left).
                cost[i][j] = 1 + min(below, left)
    return cost[0][n - 1]
