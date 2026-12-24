def equal_substring(s: str, t: str, max_cost: int) -> int:
    left = 0
    total = 0
    best = 0
    for right in range(len(s)):
        cost = abs(ord(s[right]) - ord(t[right]))
        total += cost
        while total > max_cost:
            dropped = abs(ord(s[left]) - ord(t[left]))
            left += 1
            total -= dropped
        length = right - left + 1
        best = max(best, length)
    return best
