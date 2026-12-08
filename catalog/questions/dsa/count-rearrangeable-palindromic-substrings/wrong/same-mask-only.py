def count_rearrangeable(text: str) -> int:
    # Wrong on purpose: only prefixes with identical masks pair up, so one odd letter is never allowed.
    counts = {0: 1}
    mask = 0
    total = 0
    for ch in text:
        mask ^= 1 << (ord(ch) - 97)
        total += counts.get(mask, 0)
        counts[mask] = counts.get(mask, 0) + 1
    return total
