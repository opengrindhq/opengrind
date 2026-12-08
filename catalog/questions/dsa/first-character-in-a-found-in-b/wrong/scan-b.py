def first_shared_index(a: str, b: str) -> int:
    # Wrong on purpose: scans b and reports where that letter sits in a.
    for ch in b:
        if ch in a:
            return a.index(ch)
    return -1
