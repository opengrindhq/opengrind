def max_diff(s: str) -> int:
    # Wrong on purpose: only stretches of zeros are measured, so two stretches joined across a one are missed.
    longest = length = 0
    for ch in s:
        length = length + 1 if ch == '0' else 0
        longest = max(longest, length)
    return longest if longest > 0 else -1
