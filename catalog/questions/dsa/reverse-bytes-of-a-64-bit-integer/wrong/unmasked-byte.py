def reverse_bytes(x: str) -> str:
    # Wrong on purpose: the low byte is not masked, so the bits above it leak into the answer.
    value = int(x)
    result = 0
    for _ in range(8):
        result = (result << 8) | value
        value >>= 8
    return str(result)
