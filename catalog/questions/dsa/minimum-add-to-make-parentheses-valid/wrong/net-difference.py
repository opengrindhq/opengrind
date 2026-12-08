def min_add_to_make_valid(s: str) -> int:
    # Wrong on purpose: only the totals are compared, so the order of the brackets is ignored.
    return abs(s.count("(") - s.count(")"))
