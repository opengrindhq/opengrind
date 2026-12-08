def is_match(s: str, p: str) -> bool:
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
            # The last star takes one more character, and the pattern is tried again just after it.
            j = star_j + 1
            star_i += 1
            i = star_i
        else:
            return False
    while j < len(p) and p[j] == "*":
        j += 1
    return j == len(p)
