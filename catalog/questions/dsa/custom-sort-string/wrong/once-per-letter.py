def custom_sort_string(order: str, s: str) -> str:
    # Wrong on purpose: writes each letter of order once, however often it appears in s.
    in_order = set(order)
    head = "".join(c for c in order if c in s)
    rest = "".join(c for c in s if c not in in_order)
    return head + rest
