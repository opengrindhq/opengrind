def maximum_odd_binary_number(s: str) -> str:
    # Wrong on purpose: move the last 1 to the end and leave the other bits where they are.
    i = s.rfind("1")
    return s[:i] + s[i + 1:] + "1"
