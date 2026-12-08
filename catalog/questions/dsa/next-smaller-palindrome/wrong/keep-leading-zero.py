def next_smaller_palindrome(s: str) -> str:
    # Wrong on purpose: lowers the left half and mirrors it without checking for a leading zero.
    n = len(s)
    digits = list(s[: (n + 1) // 2])
    i = len(digits) - 1
    while digits[i] == '0':
        digits[i] = '9'
        i -= 1
    digits[i] = str(int(digits[i]) - 1)
    lowered = ''.join(digits)
    return lowered + lowered[: n // 2][::-1]
