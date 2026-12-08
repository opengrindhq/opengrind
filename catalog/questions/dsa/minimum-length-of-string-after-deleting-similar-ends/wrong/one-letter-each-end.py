def minimum_length(s: str) -> int:
    # Wrong on purpose: one letter off each end per step, never the whole run.
    left, right = 0, len(s) - 1
    while left < right and s[left] == s[right]:
        left += 1
        right -= 1
    return max(0, right - left + 1)
