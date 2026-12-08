def has_alternating_bits(n: int) -> bool:
    text = bin(n)[2:]
    return all(text[i] != text[i - 1] for i in range(1, len(text)))
