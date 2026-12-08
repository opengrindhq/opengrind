def nearest_same_bits(n: int) -> list[int]:
    # Gosper's hack gives the next number; the previous one lowers a 1 bit and packs the bits below it.
    c = n & -n
    r = n + c
    nxt = (((r ^ n) >> 2) // c) | r
    prev = -1
    for i in range(1, 31):
        if not (n >> i) & 1:
            continue
        p = bin(n & ((1 << i) - 1)).count('1') + 1
        if p <= i:
            prev = ((n >> (i + 1)) << (i + 1)) | ((1 << i) - (1 << (i - p)))
            break
    return [nxt, prev]
