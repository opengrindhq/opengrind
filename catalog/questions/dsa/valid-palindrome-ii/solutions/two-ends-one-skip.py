def valid_palindrome(s: str) -> bool:
    def reads_same(lo: int, hi: int) -> bool:
        while lo < hi:
            a, b = s[lo], s[hi]
            if a != b:
                return False  # the one removal is already used
            lo += 1
            hi -= 1
        return True

    left, right = 0, len(s) - 1
    while left < right:
        first, last = s[left], s[right]
        if first != last:
            # Only removing one of these two letters can help: drop the left one, or the right one.
            return reads_same(left + 1, right) or reads_same(left, right - 1)
        left += 1
        right -= 1
    return True
