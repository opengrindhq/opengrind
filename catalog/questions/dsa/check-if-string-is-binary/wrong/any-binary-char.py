def is_binary(bits: str) -> bool:
    # Wrong on purpose: one character that is 0 or 1 is enough to say yes.
    return any(ch in '01' for ch in bits)
