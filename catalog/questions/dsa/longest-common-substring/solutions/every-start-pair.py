def longest_common_substring(str1: str, str2: str) -> int:
    n, m = len(str1), len(str2)
    best = 0
    for i in range(n):
        for j in range(m):
            k = 0  # letters matched side by side from i and j
            while i + k < n and j + k < m and str1[i + k] == str2[j + k]:
                k += 1
            best = max(best, k)
    return best
