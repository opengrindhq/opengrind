def next_palindrome(s: str) -> str:
    n = len(s)
    m = n // 2
    left = list(s[:m])
    middle = s[m:m + 1] if n % 2 else ''
    i = len(left) - 2
    while i >= 0 and left[i] >= left[i + 1]:
        i -= 1
    if i < 0:
        return ''
    j = len(left) - 1
    while left[j] <= left[i]:
        j -= 1
    left[i], left[j] = left[j], left[i]
    left[i + 1:] = reversed(left[i + 1:])
    return ''.join(left) + middle + ''.join(reversed(left))
