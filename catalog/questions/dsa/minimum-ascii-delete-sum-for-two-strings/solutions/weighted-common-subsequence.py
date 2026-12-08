def minimum_delete_sum(s1: str, s2: str) -> int:
    m, n = len(s1), len(s2)
    # prev[j]: the most valuable common subsequence of the first i-1 letters of s1 and the first j letters of s2
    prev = [0] * (n + 1)
    for i in range(1, m + 1):
        cur = [0] * (n + 1)
        for j in range(1, n + 1):
            if s1[i - 1] == s2[j - 1]:
                cur[j] = prev[j - 1] + ord(s1[i - 1])
            else:
                cur[j] = max(prev[j], cur[j - 1])
        prev = cur
    kept = prev[n]
    return sum(map(ord, s1)) + sum(map(ord, s2)) - 2 * kept
