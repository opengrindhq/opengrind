def longest_palindrome_length(s: str) -> int:
    first_seen = {0: 0}
    mask = 0
    best = 0
    for end, ch in enumerate(s, 1):
        mask ^= 1 << int(ch)
        for candidate in [mask] + [mask ^ (1 << d) for d in range(10)]:
            if candidate in first_seen:
                best = max(best, end - first_seen[candidate])
        first_seen.setdefault(mask, end)
    return best
