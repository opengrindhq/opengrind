def max_operations(s: str) -> int:
    # Wrong on purpose: adds the ones before every zero, not only the first zero after a one.
    total = 0
    for i, ch in enumerate(s):
        if ch == "0":
            total += s[:i].count("1")
    return total
