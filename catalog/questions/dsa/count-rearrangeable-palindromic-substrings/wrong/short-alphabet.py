def count_rearrangeable(text: str) -> int:
    # Wrong on purpose: the one-bit loop stops at 25, so the letter z is never tried.
    counts = {0: 1}
    mask = 0
    total = 0
    for ch in text:
        mask ^= 1 << (ord(ch) - 97)
        total += counts.get(mask, 0)
        for bit in range(25):
            total += counts.get(mask ^ (1 << bit), 0)
        counts[mask] = counts.get(mask, 0) + 1
    return total
