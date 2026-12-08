def nearest_same_bits(n: int) -> list[int]:
    # Wrong on purpose: the previous number swaps the lowest 1 bit that has a 0 right below it.
    c = n & -n
    r = n + c
    nxt = (((r ^ n) >> 2) // c) | r
    prev = -1
    for i in range(1, 31):
        if (n >> i) & 1 and not (n >> (i - 1)) & 1:
            prev = n ^ (1 << i) ^ (1 << (i - 1))
            break
    return [nxt, prev]
