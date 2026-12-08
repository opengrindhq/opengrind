def longest_repeating_substring(s: str) -> int:
    # Wrong on purpose: caps each match so the two copies never share a letter.
    n = len(s)
    best = 0
    next_row = [0] * (n + 1)
    for i in range(n - 1, -1, -1):
        cur = [0] * (n + 1)
        for j in range(i + 1, n):
            if s[i] == s[j]:
                cur[j] = next_row[j + 1] + 1
                best = max(best, min(cur[j], j - i))
        next_row = cur
    return best
