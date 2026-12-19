def longest_common_subsequence(text1: str, text2: str) -> int:
    def is_subsequence(small: str, big: str) -> bool:
        # Walk big once, matching the letters of small in order.
        at = 0
        for letter in big:
            if at < len(small) and small[at] == letter:
                at += 1
        return at == len(small)

    m = len(text1)
    best = 0
    # Each bit of mask says whether that letter of text1 is kept.
    for mask in range(1 << m):
        kept = ""
        for i in range(m):
            if mask >> i & 1:
                kept += text1[i]
        # Only a longer choice can beat best, so a shorter one is not checked.
        if len(kept) > best and is_subsequence(kept, text2):
            best = len(kept)
    return best
