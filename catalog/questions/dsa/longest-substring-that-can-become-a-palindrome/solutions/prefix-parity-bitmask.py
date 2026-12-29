def longest_palindrome_length(s: str) -> int:
    first_seen = {0: 0}  # after how many digits each set of odd digits first came up
    mask = 0  # one bit per digit: 1 when its count so far is odd
    best = 0
    for end, ch in enumerate(s, 1):
        mask ^= 1 << int(ch)
        start = end
        for candidate in [mask] + [mask ^ (1 << d) for d in range(10)]:
            if candidate in first_seen:
                start = min(start, first_seen[candidate])
        length = end - start
        best = max(best, length)
        first_seen.setdefault(mask, end)
    return best
