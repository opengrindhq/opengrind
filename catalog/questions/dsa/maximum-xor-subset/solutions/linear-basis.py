def max_xor_subset(arr: list[int]) -> int:
    basis = [0] * 31
    for x in arr:
        for bit in range(30, -1, -1):
            if not ((x >> bit) & 1):
                continue
            if basis[bit] == 0:
                basis[bit] = x
                break
            x ^= basis[bit]
    best = 0
    for bit in range(30, -1, -1):
        if basis[bit] and (best ^ basis[bit]) > best:
            best ^= basis[bit]
    return best
