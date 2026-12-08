def valid_palindrome(s: str) -> bool:
    # Wrong on purpose: at the first mismatch, only the left letter is ever removed.
    l, r = 0, len(s) - 1
    while l < r and s[l] == s[r]:
        l += 1
        r -= 1
    if l >= r:
        return True
    rest = s[l + 1:r + 1]
    return rest == rest[::-1]
