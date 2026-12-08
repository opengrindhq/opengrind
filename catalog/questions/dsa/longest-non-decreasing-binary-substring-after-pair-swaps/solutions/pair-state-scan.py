def longest_sorted_substring(s: str) -> int:
    x = 0  # longest run ending in 0 (all zeros so far)
    y = 0  # longest non-decreasing run ending in 1
    best = 0
    for i in range(0, len(s), 2):
        a, b = s[i], s[i + 1]
        if a == b:
            if a == '0':
                x, y = x + 2, 0
            else:
                x, y = 0, max(x, y) + 2
        else:
            best = max(best, max(x, y) + 1)
            x, y = 1, x + 2
        best = max(best, x, y)
    return best
