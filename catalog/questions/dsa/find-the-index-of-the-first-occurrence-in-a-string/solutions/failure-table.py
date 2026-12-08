def str_str(haystack: str, needle: str) -> int:
    m = len(needle)
    fail = [0] * m
    k = 0
    for i in range(1, m):
        while k and needle[i] != needle[k]:
            k = fail[k - 1]
        if needle[i] == needle[k]:
            k += 1
        fail[i] = k
    k = 0
    for i, letter in enumerate(haystack):
        while k and letter != needle[k]:
            k = fail[k - 1]
        if letter == needle[k]:
            k += 1
        if k == m:
            return i - m + 1
    return -1
