def valid_palindrome(s: str) -> bool:
    def reads_same_between(l: int, r: int) -> bool:
        while l < r:
            if s[l] != s[r]:
                return False
            l += 1
            r -= 1
        return True

    l, r = 0, len(s) - 1
    while l < r:
        if s[l] != s[r]:
            # One removal can only fix the first mismatch: drop the left letter or the right letter.
            return reads_same_between(l + 1, r) or reads_same_between(l, r - 1)
        l += 1
        r -= 1
    return True
