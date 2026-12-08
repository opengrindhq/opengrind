def twos_complement(s: str) -> str:
    t = ['1' if c == '0' else '0' for c in s]
    i = len(t) - 1
    while i >= 0 and t[i] == '1':
        t[i] = '0'
        i -= 1
    if i >= 0:
        t[i] = '1'
    return ''.join(t)
