def minimum_delete_sum(s1: str, s2: str) -> int:
    def in_order(small: str, big: str) -> bool:
        # Walk big once, matching the letters of small in order.
        at = 0
        for letter in big:
            if at < len(small) and small[at] == letter:
                at += 1
        return at == len(small)

    total = sum(map(ord, s1)) + sum(map(ord, s2))
    best = total
    # Each bit of mask says whether that letter of s1 is kept.
    for mask in range(1 << len(s1)):
        kept = ""
        worth = 0
        for i in range(len(s1)):
            if mask >> i & 1:
                kept += s1[i]
                worth += ord(s1[i])
        # A kept letter is saved in both strings, so its value comes off the total twice.
        cost = total - 2 * worth
        fits = in_order(kept, s2)
        if fits and cost < best:
            best = cost
    return best
