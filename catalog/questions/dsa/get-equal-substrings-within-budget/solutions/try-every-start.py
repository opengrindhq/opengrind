def equal_substring(s: str, t: str, max_cost: int) -> int:
    best = 0
    n = len(s)
    for start in range(n):
        total = 0
        for end in range(start, n):
            total += abs(ord(s[end]) - ord(t[end]))
            if total > max_cost:
                break
            best = max(best, end - start + 1)
    return best
