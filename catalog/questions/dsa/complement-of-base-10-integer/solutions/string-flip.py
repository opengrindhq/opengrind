def bitwise_complement(n: int) -> int:
    bits = bin(n)[2:]  # n in binary, with no leading zeros; 0 gives "0"
    flipped = []
    for bit in bits:
        opposite = "1" if bit == "0" else "0"
        flipped.append(opposite)
    return int("".join(flipped), 2)
