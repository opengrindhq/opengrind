def max_difference(mat: list[list[int]]) -> int:
    n = len(mat)
    ans = -10**9
    for c in range(n - 1):
        for d in range(n - 1):
            # The best first cell for (c, d): the largest value strictly below and strictly to the right.
            partner = mat[c + 1][d + 1]
            for a in range(c + 1, n):
                for b in range(d + 1, n):
                    partner = max(partner, mat[a][b])
            diff = partner - mat[c][d]
            ans = max(ans, diff)
    return ans
