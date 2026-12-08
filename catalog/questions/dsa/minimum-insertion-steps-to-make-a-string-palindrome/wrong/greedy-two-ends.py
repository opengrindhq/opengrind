def min_insertions(s: str) -> int:
    # Wrong on purpose: on a mismatch, pay one insertion and step the left end only.
    left, right, count = 0, len(s) - 1, 0
    while left < right:
        if s[left] == s[right]:
            left += 1
            right -= 1
        else:
            count += 1
            left += 1
    return count
