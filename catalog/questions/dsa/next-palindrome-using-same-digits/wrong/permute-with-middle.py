def next_palindrome(s: str) -> str:
    # Wrong on purpose: the middle digit is rearranged along with the left half.
    n = len(s)
    half = list(s[:(n + 1) // 2])
    i = len(half) - 2
    while i >= 0 and half[i] >= half[i + 1]:
        i -= 1
    if i < 0:
        return ''
    j = len(half) - 1
    while half[j] <= half[i]:
        j -= 1
    half[i], half[j] = half[j], half[i]
    half[i + 1:] = reversed(half[i + 1:])
    made = list(half)
    for k in range(n // 2 - 1, -1, -1):
        made.append(half[k])
    return ''.join(made)
