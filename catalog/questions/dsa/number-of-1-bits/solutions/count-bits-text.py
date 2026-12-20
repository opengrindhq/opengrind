def hamming_weight(n: int) -> int:
    binary = format(n, "b")
    return binary.count("1")
