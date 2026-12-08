def wonderful_substrings(word: str) -> int:
    # Wrong on purpose: the flip-check loop covers only nine bits, so the tenth letter is never matched.
    seen = [0] * 1024
    seen[0] = 1
    mask = 0
    total = 0
    for ch in word:
        mask ^= 1 << (ord(ch) - ord("a"))
        total += seen[mask]
        for bit in range(9):
            total += seen[mask ^ (1 << bit)]
        seen[mask] += 1
    return total
