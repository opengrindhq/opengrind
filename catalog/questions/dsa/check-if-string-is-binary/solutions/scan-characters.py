def is_binary(bits: str) -> bool:
    for ch in bits:
        if ch != '0' and ch != '1':
            return False
    return True
