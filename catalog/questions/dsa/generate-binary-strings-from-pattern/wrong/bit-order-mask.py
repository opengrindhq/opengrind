def expand_pattern(pattern: str) -> list[str]:
    # Wrong on purpose: the lowest bit fills the leftmost question mark, so the order is not sorted.
    slots = [i for i, ch in enumerate(pattern) if ch == '?']
    out = []
    for mask in range(1 << len(slots)):
        chars = list(pattern)
        for bit, pos in enumerate(slots):
            chars[pos] = '1' if (mask >> bit) & 1 else '0'
        out.append(''.join(chars))
    return out
