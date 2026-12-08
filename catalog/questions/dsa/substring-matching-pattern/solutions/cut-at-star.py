def has_match(s: str, p: str) -> bool:
    star = p.index("*")
    head, tail = p[:star], p[star + 1:]
    start = s.find(head)
    if start == -1:
        return False
    return s.find(tail, start + len(head)) != -1
