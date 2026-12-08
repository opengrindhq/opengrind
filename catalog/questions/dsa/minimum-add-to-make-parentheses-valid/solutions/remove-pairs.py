def min_add_to_make_valid(s: str) -> int:
    # Each "()" pair needs no insertion, so drop pairs until none are left.
    while "()" in s:
        s = s.replace("()", "")
    return len(s)
