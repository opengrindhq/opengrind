def count_occurrences(text: str, pattern: str) -> int:
    s = pattern + "#" + text
    n = len(s)
    m = len(pattern)
    z = [0] * n
    left = right = 0
    for i in range(1, n):
        if i < right:
            z[i] = min(right - i, z[i - left])
        while i + z[i] < n and s[z[i]] == s[i + z[i]]:
            z[i] += 1
        if i + z[i] > right:
            left, right = i, i + z[i]
    return sum(1 for i in range(m + 1, n) if z[i] >= m)
