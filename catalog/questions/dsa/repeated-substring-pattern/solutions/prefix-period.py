def repeated_substring_pattern(s: str) -> bool:
    n = len(s)
    # border[i] is the length of the longest proper prefix of s[:i + 1] that is also a suffix of it.
    border = [0] * n
    k = 0
    for i in range(1, n):
        while k > 0 and s[i] != s[k]:
            k = border[k - 1]
        if s[i] == s[k]:
            k += 1
        border[i] = k
    period = n - border[-1]
    spare = n % period
    return border[-1] > 0 and spare == 0
