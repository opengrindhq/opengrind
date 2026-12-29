def twos_complement(s: str) -> str:
    out = ''
    carry = 1  # the one to add
    for i in range(len(s) - 1, -1, -1):
        flipped = 1 if s[i] == '0' else 0
        total = flipped + carry
        digit = total % 2
        carry = total // 2
        out = str(digit) + out
    return out
