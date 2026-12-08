def min_add_to_make_valid(s: str) -> int:
    # Wrong on purpose: the brackets still open at the end are never counted.
    waiting = 0
    inserted = 0
    for ch in s:
        if ch == "(":
            waiting += 1
        elif waiting:
            waiting -= 1
        else:
            inserted += 1
    return inserted
