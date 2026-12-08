def min_operations(s: str) -> int:
    n = len(s)
    # z[i] is the length of the match between s and s[i:].
    z = [0] * n
    if n > 0:
        z[0] = n
    l, r = 0, 0
    for i in range(1, n):
        if i < r:
            z[i] = min(r - i, z[i - l])
        while i + z[i] < n and s[z[i]] == s[i + z[i]]:
            z[i] += 1
        if i + z[i] > r:
            l, r = i, i + z[i]
    best = [0] * (n + 1)
    for length in range(1, n + 1):
        best[length] = best[length - 1] + 1
        half = length // 2
        if length % 2 == 0 and z[half] >= half:
            best[length] = min(best[length], best[half] + 1)
    return best[n]
