def max_consecutive_ones(s: str, k: int) -> int:
    # Wrong on purpose: k is treated as a budget of zeros flipped anywhere.
    best = 0
    left = 0
    zeros = 0
    for right, c in enumerate(s):
        if c == '0':
            zeros += 1
        while zeros > k:
            if s[left] == '0':
                zeros -= 1
            left += 1
        best = max(best, right - left + 1)
    return best
