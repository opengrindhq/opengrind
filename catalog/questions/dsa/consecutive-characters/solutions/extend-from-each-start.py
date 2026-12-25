def max_power(s: str) -> int:
    best = 0
    for start in range(len(s)):
        end = start
        while end < len(s) and s[end] == s[start]:
            end += 1
        length = end - start
        best = max(best, length)
    return best
