def next_smaller_palindrome(s: str) -> str:
    n = len(s)
    digits = list(s[: (n + 1) // 2])
    i = len(digits) - 1
    while digits[i] == '0':
        digits[i] = '9'
        i -= 1
    digits[i] = str(int(digits[i]) - 1)
    # A leading zero means no palindrome of this length fits.
    if digits[0] == '0':
        return '0' if n == 1 else '9' * (n - 1)
    lowered = ''.join(digits)
    return lowered + lowered[: n // 2][::-1]
