def di_string_match(s: str) -> list[int]:
    lo, hi = 0, len(s)
    perm = []
    for ch in s:
        # An I is followed by a bigger number, so the smallest free one is safe. A D is the mirror image.
        if ch == "I":
            perm.append(lo)
            lo += 1
        else:
            perm.append(hi)
            hi -= 1
    perm.append(lo)
    return perm
