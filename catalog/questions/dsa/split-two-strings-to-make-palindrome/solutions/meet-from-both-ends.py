def check_palindrome_formation(a: str, b: str) -> bool:
    def can_meet(x: str, y: str) -> bool:
        # x gives the left piece and y gives the right piece.
        i, j = 0, len(x) - 1
        while i < j:
            left, right = x[i], y[j]
            if left != right:
                # No cut may use both letters, so the middle comes whole from x or whole from y.
                return is_palindrome(x, i, j) or is_palindrome(y, i, j)
            i += 1
            j -= 1
        return True

    def is_palindrome(s: str, lo: int, hi: int) -> bool:
        while lo < hi:
            first, last = s[lo], s[hi]
            if first != last:
                return False
            lo += 1
            hi -= 1
        return True

    return can_meet(a, b) or can_meet(b, a)
