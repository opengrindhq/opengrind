def gray_code(n):
    seq = [0]
    for bit in range(n):
        top = 1 << bit
        seq += [x | top for x in reversed(seq)]
    return seq
