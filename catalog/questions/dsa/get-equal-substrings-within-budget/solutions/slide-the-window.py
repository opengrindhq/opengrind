def equal_substring(s: str, t: str, max_cost: int) -> int:
    left = 0
    total = 0
    best = 0
    for right in range(len(s)):
        total += abs(ord(s[right]) - ord(t[right]))
        while total > max_cost:
            total -= abs(ord(s[left]) - ord(t[left]))
            left += 1
        best = max(best, right - left + 1)
    return best
