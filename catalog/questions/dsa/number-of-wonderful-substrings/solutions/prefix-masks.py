def wonderful_substrings(word: str) -> int:
    # seen[mask] counts the earlier running flag sets equal to mask, starting with the empty prefix.
    seen = [0] * 1024
    seen[0] = 1
    mask = 0
    total = 0
    for ch in word:
        mask ^= 1 << (ord(ch) - ord("a"))
        # A substring is wonderful when its flags are zero or a single bit, so pair with those earlier sets.
        total += seen[mask]
        for bit in range(10):
            total += seen[mask ^ (1 << bit)]
        seen[mask] += 1
    return total
