def has_alternating_bits(n: int) -> bool:
    text = bin(n)[2:]  # the bits of n, highest first, without Python's 0b in front
    for i in range(1, len(text)):
        left = text[i - 1]
        right = text[i]
        differs = left != right
        if not differs:
            return False
    return True
