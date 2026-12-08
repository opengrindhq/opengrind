def check_palindrome_formation(a: str, b: str) -> bool:
    def can_meet(x: str, y: str) -> bool:
        # Strip the outer letters that already agree, then test the middle piece left in either string.
        i, j = 0, len(x) - 1
        while i < j and x[i] == y[j]:
            i += 1
            j -= 1
        if i >= j:
            return True
        return is_palindrome(x, i, j) or is_palindrome(y, i, j)

    def is_palindrome(s: str, i: int, j: int) -> bool:
        while i < j:
            if s[i] != s[j]:
                return False
            i += 1
            j -= 1
        return True

    return can_meet(a, b) or can_meet(b, a)
