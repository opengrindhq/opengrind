def gray_code(n):
    seq = [0]
    for bit in range(n):
        top = 1 << bit
        size = len(seq)
        for i in range(size - 1, -1, -1):
            old = seq[i]
            value = old | top
            seq.append(value)
    return seq
