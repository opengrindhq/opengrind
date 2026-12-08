def minimum_length(s: str) -> int:
    # Wrong on purpose: one round of whole-run removal, then stop.
    left, right = 0, len(s) - 1
    if left < right and s[left] == s[right]:
        mark = s[left]
        while left <= right and s[left] == mark:
            left += 1
        while left <= right and s[right] == mark:
            right -= 1
    return max(0, right - left + 1)
