def is_match(s: str, p: str) -> bool:
    # Wrong on purpose: a star eats every matching letter and never gives any back.
    i = j = 0
    while j < len(p):
        if j + 1 < len(p) and p[j + 1] == '*':
            c = p[j]
            while i < len(s) and (s[i] == c or c == '.'):
                i += 1
            j += 2
        elif i < len(s) and p[j] in (s[i], '.'):
            i += 1
            j += 1
        else:
            return False
    return i == len(s)
