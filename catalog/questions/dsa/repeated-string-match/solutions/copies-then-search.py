def repeated_string_match(a: str, b: str) -> int:
    copies = -(-len(b) // len(a))
    for k in (copies, copies + 1):
        joined = a * k
        start = joined.find(b)
        if start >= 0:
            return k
    return -1
