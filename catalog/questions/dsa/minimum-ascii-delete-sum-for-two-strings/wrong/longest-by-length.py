def minimum_delete_sum(s1: str, s2: str) -> int:
    # Wrong on purpose: picks the common subsequence with the most letters, not the largest total value.
    m, n = len(s1), len(s2)
    length = [[0] * (n + 1) for _ in range(m + 1)]
    for i in range(1, m + 1):
        for j in range(1, n + 1):
            if s1[i - 1] == s2[j - 1]:
                length[i][j] = length[i - 1][j - 1] + 1
            else:
                length[i][j] = max(length[i - 1][j], length[i][j - 1])
    kept = 0
    i, j = m, n
    while i > 0 and j > 0:
        if s1[i - 1] == s2[j - 1]:
            kept += ord(s1[i - 1])
            i -= 1
            j -= 1
        elif length[i - 1][j] >= length[i][j - 1]:
            i -= 1
        else:
            j -= 1
    return sum(map(ord, s1)) + sum(map(ord, s2)) - 2 * kept
