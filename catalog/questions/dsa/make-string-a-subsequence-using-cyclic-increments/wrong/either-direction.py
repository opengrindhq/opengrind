def can_make_subsequence(str1: str, str2: str) -> bool:
    # Wrong on purpose: a letter may match a neighbour on either side, so a bump seems to work backwards too.
    j = 0
    m = len(str2)
    for c in str1:
        if j == m:
            break
        if abs(ord(str2[j]) - ord(c)) <= 1:
            j += 1
    return j == m
