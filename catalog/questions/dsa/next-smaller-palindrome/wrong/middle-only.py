def next_smaller_palindrome(s: str) -> str:
    # Wrong on purpose: lowers only the middle digit, and gives up when that digit is zero.
    n = len(s)
    mid = (n - 1) // 2
    if s[mid] == '0':
        return '0' if n == 1 else '9' * (n - 1)
    lowered = s[:mid] + str(int(s[mid]) - 1)
    return lowered + lowered[: n // 2][::-1]
