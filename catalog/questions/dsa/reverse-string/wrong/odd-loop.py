def reverse_string(s):
    # Wrong on purpose: the loop runs one step too far, so an even-length list gets its middle pair swapped back.
    n = len(s)
    for i in range(n // 2 + 1):
        j = n - 1 - i
        s[i], s[j] = s[j], s[i]
