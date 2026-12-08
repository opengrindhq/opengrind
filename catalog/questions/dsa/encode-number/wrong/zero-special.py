def encode_number(num: int) -> str:
    # Wrong on purpose: zero is special-cased to '0', but its code is the empty string.
    if num == 0:
        return '0'
    return bin(num + 1)[3:]
