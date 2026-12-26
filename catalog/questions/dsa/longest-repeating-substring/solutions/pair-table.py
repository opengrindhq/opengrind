def longest_repeating_substring(s: str) -> int:
    n = len(s)
    best = 0
    next_row = [0] * (n + 1)
    for i in range(n - 1, -1, -1):
        cur = [0] * (n + 1)
        for j in range(i + 1, n):
            # How far the starts one letter later match.
            before = next_row[j + 1]
            if s[i] == s[j]:
                cur[j] = before + 1
                best = max(best, cur[j])
        next_row = cur
    return best
