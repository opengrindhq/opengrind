def twos_complement(s: str) -> str:
    flipped = []
    for bit in s:
        flipped.append('1' if bit == '0' else '0')
    t = flipped[:]  # the answer starts as the flipped bits
    i = len(t) - 1
    while i >= 0 and t[i] == '1':
        t[i] = '0'
        i -= 1
    if i >= 0:
        t[i] = '1'
    return ''.join(t)
