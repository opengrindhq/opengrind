def is_match(s: str, p: str) -> bool:
    # Wrong on purpose: once the text is used up, whatever is left of the pattern is ignored.
    i = j = 0
    star_j = -1
    star_i = 0
    while i < len(s):
        if j < len(p) and (p[j] == "?" or p[j] == s[i]):
            i += 1
            j += 1
        elif j < len(p) and p[j] == "*":
            star_j = j
            star_i = i
            j += 1
        elif star_j != -1:
            j = star_j + 1
            star_i += 1
            i = star_i
        else:
            return False
    return True
