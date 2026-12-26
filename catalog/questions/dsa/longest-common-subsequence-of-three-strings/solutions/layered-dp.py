def lcs_of_three(a: str, b: str, c: str) -> int:
    n, m, k = len(a), len(b), len(c)
    # prev[j][t]: the answer for the first i - 1 letters of a, the first j of b and the first t of c.
    # An empty beginning shares nothing, so row 0 and column 0 stay 0 in every layer.
    prev = [[0] * (k + 1) for _ in range(m + 1)]
    for i in range(1, n + 1):
        x = a[i - 1]
        cur = [[0] * (k + 1) for _ in range(m + 1)]
        for j in range(1, m + 1):
            y = b[j - 1]
            for t in range(1, k + 1):
                z, shorter = c[t - 1], prev[j - 1][t - 1]
                same = x == y == z
                drop_a, drop_b, drop_c = prev[j][t], cur[j - 1][t], cur[j][t - 1]
                if same:
                    # All three end in the same letter: end the shared string with it.
                    cur[j][t] = shorter + 1
                else:
                    # At least one newest letter goes unused, so drop the one that costs least.
                    cur[j][t] = max(drop_a, drop_b, drop_c)
        prev = cur
    return prev[m][k]
