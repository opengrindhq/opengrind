def nearest_same_bits(n: int) -> list[int]:
    # Wrong on purpose: the next number moves one 1 up and leaves the 1s below it where they are.
    nxt = -1
    for i in range(1, 32):
        if not (n >> i) & 1 and (n >> (i - 1)) & 1:
            nxt = n ^ (1 << i) ^ (1 << (i - 1))
            break
    prev = -1
    ones = 0
    for i in range(31):
        if not (n >> i) & 1:
            continue
        ones += 1
        if ones <= i:
            prev = ((n >> (i + 1)) << (i + 1)) | ((1 << i) - (1 << (i - ones)))
            break
    return [nxt, prev]
