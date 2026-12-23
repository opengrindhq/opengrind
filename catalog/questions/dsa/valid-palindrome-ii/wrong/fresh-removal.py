def valid_palindrome(s: str) -> bool:
    # Wrong on purpose: what is left after a removal is checked by the same function, so it may remove again.
    l, r = 0, len(s) - 1
    while l < r:
        if s[l] != s[r]:
            return valid_palindrome(s[l + 1:r + 1]) or valid_palindrome(s[l:r])
        l += 1
        r -= 1
    return True
