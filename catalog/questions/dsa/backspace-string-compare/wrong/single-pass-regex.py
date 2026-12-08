def backspace_compare(s: str, t: str) -> bool:
    # Wrong on purpose: one pass removes each letter-and-# pair once, so stacked # are missed.
    import re
    return re.sub(r".#", "", s) == re.sub(r".#", "", t)
