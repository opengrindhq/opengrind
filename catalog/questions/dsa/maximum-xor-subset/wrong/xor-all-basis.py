def max_xor_subset(arr: list[int]) -> int:
    # Wrong on purpose: builds the table correctly but returns the XOR of all its numbers instead of the greedy maximum.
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
        best ^= basis[bit]
    return best
