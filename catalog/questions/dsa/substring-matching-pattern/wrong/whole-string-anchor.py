def has_match(s: str, p: str) -> bool:
    # Wrong on purpose: requires the match to start at the very beginning and end at the very end of s.
    star = p.index("*")
    head, tail = p[:star], p[star + 1:]
    return s.startswith(head) and s.endswith(tail)
