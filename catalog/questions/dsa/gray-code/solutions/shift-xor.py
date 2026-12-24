def gray_code(n):
    seq = []
    for i in range(1 << n):
        half = i >> 1
        value = i ^ half
        seq.append(value)
    return seq
