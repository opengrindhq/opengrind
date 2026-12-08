def is_k_palindrome(s: str, k: int) -> bool:
    # Wrong on purpose: counts mismatched outer pairs, one removal each.
    left, right = 0, len(s) - 1
    mismatches = 0
    while left < right:
        if s[left] != s[right]:
            mismatches += 1
        left += 1
        right -= 1
    return mismatches <= k
