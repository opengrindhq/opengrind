def longest_two_distinct(s):
    best = 0
    for start in range(len(s)):
        seen = set()
        length = 0
        for end in range(start, len(s)):
            ch = s[end]
            seen.add(ch)
            if len(seen) > 2:
                break
            length = end - start + 1
        best = max(best, length)
    return best
