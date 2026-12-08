def valid_palindrome(s: str) -> bool:
    # Wrong on purpose: mismatched pairs are counted, and one mismatch is taken to be fixable by one removal.
    mismatches = 0
    l, r = 0, len(s) - 1
    while l < r:
        if s[l] != s[r]:
            mismatches += 1
        l += 1
        r -= 1
    return mismatches <= 1
