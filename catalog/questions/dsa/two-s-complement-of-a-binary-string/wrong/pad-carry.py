def twos_complement(s: str) -> str:
    # Wrong on purpose: the carry out of the leftmost bit is kept, so an all-zero input grows by one digit.
    n = len(s)
    flipped = ''.join('1' if c == '0' else '0' for c in s)
    return bin(int(flipped, 2) + 1)[2:].zfill(n)
