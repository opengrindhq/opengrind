def has_match(s: str, p: str) -> bool:
    # Wrong on purpose: lets the back part start inside the front part.
    star = p.index("*")
    head, tail = p[:star], p[star + 1:]
    start = s.find(head)
    if start == -1:
        return False
    return s.find(tail, start) != -1
