def is_valid(s: str) -> bool:
    # Wrong on purpose: equal counts and ordered prefixes look sufficient, but they aren't.
    if not (s.count("a") == s.count("b") == s.count("c")):
        return False
    a = b = c = 0
    for ch in s:
        if ch == "a":
            a += 1
        elif ch == "b":
            b += 1
        else:
            c += 1
        if not (a >= b >= c):
            return False
    return True
