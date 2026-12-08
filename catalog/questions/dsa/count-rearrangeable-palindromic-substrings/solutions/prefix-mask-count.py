def count_rearrangeable(text: str) -> int:
    # A substring is valid when its two end masks differ in at most one bit.
    counts = {0: 1}
    mask = 0
    total = 0
    for ch in text:
        mask ^= 1 << (ord(ch) - 97)
        total += counts.get(mask, 0)
        for bit in range(26):
            total += counts.get(mask ^ (1 << bit), 0)
        counts[mask] = counts.get(mask, 0) + 1
    return total
