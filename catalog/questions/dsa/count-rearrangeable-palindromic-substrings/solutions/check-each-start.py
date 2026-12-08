def count_rearrangeable(text: str) -> int:
    total = 0
    n = len(text)
    for start in range(n):
        odd = 0
        for end in range(start, n):
            odd ^= 1 << (ord(text[end]) - 97)
            if odd & (odd - 1) == 0:
                total += 1
    return total
