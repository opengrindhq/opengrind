def can_make_subsequence(str1: str, str2: str) -> bool:
    # Wrong on purpose: a bump moves a letter forward, but a z is never bumped around to a.
    j = 0
    m = len(str2)
    for c in str1:
        if j == m:
            break
        if str2[j] == c or (c != "z" and str2[j] == chr(ord(c) + 1)):
            j += 1
    return j == m
