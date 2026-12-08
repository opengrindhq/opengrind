def repeated_string_match(a: str, b: str) -> int:
    copies = -(-len(b) // len(a))
    for k in (copies, copies + 1):
        if b in a * k:
            return k
    return -1
