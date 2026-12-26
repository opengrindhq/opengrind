def next_smaller_palindrome(s: str) -> str:
    n = len(s)
    half = list(s[: (n + 1) // 2])
    i = len(half) - 1
    while half[i] == '0':
        half[i] = '9'
        i -= 1
    half[i] = str(int(half[i]) - 1)
    # A leading zero means no palindrome of this length is smaller.
    if half[0] == '0':
        return '0' if n == 1 else '9' * (n - 1)
    lowered = ''.join(half)
    return lowered + lowered[: n // 2][::-1]
