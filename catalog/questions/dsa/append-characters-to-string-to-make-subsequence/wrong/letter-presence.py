def append_characters(s: str, t: str) -> int:
    # Wrong on purpose: counts the letters of t that s never uses, ignoring their order.
    return sum(1 for c in t if c not in s)
