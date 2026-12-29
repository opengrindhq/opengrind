def next_palindrome(s: str) -> str:
    n = len(s)
    m = n // 2
    middle = s[m:m + 1] if n % 2 else ''
    left = list(s[:m])
    last = m - 1
    tail = last
    i = tail - 1
    while i >= 0 and left[i] >= left[tail]:
        tail = i
        i -= 1
    if i < 0:
        return ''
    j = last
    while left[j] <= left[i]:
        j -= 1
    left[i], left[j] = left[j], left[i]
    left[tail:] = reversed(left[tail:])
    half = ''.join(left)
    return half + middle + half[::-1]
