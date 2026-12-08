def reverse_bytes(x: str) -> str:
    value = int(x)
    result = 0
    for _ in range(8):
        result = (result << 8) | (value & 0xFF)
        value >>= 8
    return str(result)
