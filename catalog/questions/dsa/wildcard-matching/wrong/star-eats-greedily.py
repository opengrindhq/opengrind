def is_match(s: str, p: str) -> bool:
    # Wrong on purpose: a star absorbs characters for as long as it can and never lets the pattern move on.
    i = j = 0
    while i < len(s):
        if j < len(p) and p[j] == "*":
            i += 1
        elif j < len(p) and (p[j] == "?" or p[j] == s[i]):
            i += 1
            j += 1
        else:
            return False
    while j < len(p) and p[j] == "*":
        j += 1
    return j == len(p)
