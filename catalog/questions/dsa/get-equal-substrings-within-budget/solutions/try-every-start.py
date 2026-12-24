def equal_substring(s: str, t: str, max_cost: int) -> int:
    best = 0
    for start in range(len(s)):
        total = 0
        for end in range(start, len(s)):
            cost = abs(ord(s[end]) - ord(t[end]))
            total += cost
            if total > max_cost:
                break
            length = end - start + 1
            best = max(best, length)
    return best
