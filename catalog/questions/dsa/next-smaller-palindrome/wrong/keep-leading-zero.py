def next_smaller_palindrome(s: str) -> str:
    # Wrong on purpose: takes one from the left half and copies it back without checking for a leading zero.
    n = len(s)
    half = list(s[: (n + 1) // 2])
    i = len(half) - 1
    while half[i] == '0':
        half[i] = '9'
        i -= 1
    half[i] = str(int(half[i]) - 1)
    lowered = ''.join(half)
    return lowered + lowered[: n // 2][::-1]
