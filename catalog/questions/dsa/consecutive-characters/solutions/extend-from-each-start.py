def max_power(s: str) -> int:
    best = 0
    for start in range(len(s)):
        end = start
        while end < len(s) and s[end] == s[start]:
            end += 1
        best = max(best, end - start)
    return best
