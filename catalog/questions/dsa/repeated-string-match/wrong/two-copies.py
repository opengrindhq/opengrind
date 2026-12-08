def repeated_string_match(a: str, b: str) -> int:
    # Wrong on purpose: assumes two copies are always enough.
    if b in a:
        return 1
    if b in a + a:
        return 2
    return -1
