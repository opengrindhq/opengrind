def can_make_subsequence(str1: str, str2: str) -> bool:
    j = 0
    m = len(str2)
    for c in str1:
        if j == m:
            break
        bumped = "a" if c == "z" else chr(ord(c) + 1)
        if str2[j] == c or str2[j] == bumped:
            j += 1
    return j == m
