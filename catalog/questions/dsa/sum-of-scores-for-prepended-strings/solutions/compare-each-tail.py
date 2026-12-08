def sum_scores(s: str) -> int:
    n = len(s)
    total = 0
    for start in range(n):
        k = 0
        while start + k < n and s[k] == s[start + k]:
            k += 1
        total += k
    return total
