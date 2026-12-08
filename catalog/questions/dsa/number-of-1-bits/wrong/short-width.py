def hamming_weight(n: int) -> int:
    # Wrong on purpose: looks at 30 bit positions only, so bit 30 is ignored.
    count = 0
    for position in range(30):
        count += (n >> position) & 1
    return count
