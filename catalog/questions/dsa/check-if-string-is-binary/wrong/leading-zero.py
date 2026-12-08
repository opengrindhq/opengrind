def is_binary(bits: str) -> bool:
    # Wrong on purpose: a leading zero is treated as invalid.
    if len(bits) > 1 and bits[0] == '0':
        return False
    return all(ch in '01' for ch in bits)
