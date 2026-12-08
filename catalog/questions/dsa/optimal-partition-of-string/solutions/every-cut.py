def partition_string(s: str) -> int:
    n = len(s)
    best = [0] + [10**9] * n
    for i in range(1, n + 1):
        for j in range(i):
            piece = s[j:i]
            if len(set(piece)) == len(piece):
                best[i] = min(best[i], best[j] + 1)
    return best[n]
