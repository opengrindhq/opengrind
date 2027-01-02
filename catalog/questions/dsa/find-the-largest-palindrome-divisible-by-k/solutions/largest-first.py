def largest_palindrome(n: int, k: int) -> str:
    half = n // 2
    # The free digits: the first half, and the middle digit when n is odd.
    digits = [9] * (n - half)
    while digits[0] > 0:  # no leading zero
        head = "".join(str(d) for d in digits)
        number = head + head[:half][::-1]
        rest = 0
        for ch in number:
            rest = (rest * 10 + int(ch)) % k
        if rest == 0:
            return number
        # Count the free digits down by one.
        i = len(digits) - 1
        while digits[i] == 0:
            digits[i] = 9
            i -= 1
        digits[i] -= 1
    return ""
