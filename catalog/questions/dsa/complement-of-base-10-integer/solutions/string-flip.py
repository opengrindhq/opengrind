def bitwise_complement(n: int) -> int:
    flipped = "".join("1" if bit == "0" else "0" for bit in bin(n)[2:])
    return int(flipped, 2)
