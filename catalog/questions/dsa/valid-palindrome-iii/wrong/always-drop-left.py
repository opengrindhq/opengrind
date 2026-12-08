def is_k_palindrome(s: str, k: int) -> bool:
    # Wrong on purpose: on a mismatch, always removes the left letter.
    left, right = 0, len(s) - 1
    removed = 0
    while left < right:
        if s[left] == s[right]:
            left += 1
            right -= 1
        else:
            removed += 1
            left += 1
    return removed <= k
