def partition_string(s: str) -> int:
    n = len(s)
    best = [0] + [10**9] * n  # best[i]: the fewest pieces for the first i letters
    start = 0  # where the last piece of this best cover begins
    for i in range(1, n + 1):
        for j in range(i):
            piece = s[j:i]
            if len(set(piece)) == len(piece) and best[j] + 1 < best[i]:
                best[i] = best[j] + 1
                start = j
    return best[n]
