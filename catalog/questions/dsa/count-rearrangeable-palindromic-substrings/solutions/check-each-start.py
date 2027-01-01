def count_rearrangeable(text: str) -> int:
    total = 0
    n = len(text)
    for start in range(n):
        odd = 0  # one bit per letter: 1 when its count in the substring is odd
        for end in range(start, n):
            odd ^= 1 << (ord(text[end]) - ord("a"))
            # Removing the lowest 1 leaves nothing when at most one letter is odd.
            if odd & (odd - 1) == 0:
                total += 1
    return total
