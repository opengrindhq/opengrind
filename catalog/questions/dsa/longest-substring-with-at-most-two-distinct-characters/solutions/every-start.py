def longest_two_distinct(s):
    best = 0
    for i in range(len(s)):
        seen = set()
        for j in range(i, len(s)):
            seen.add(s[j])
            if len(seen) > 2:
                break
            best = max(best, j - i + 1)
    return best
