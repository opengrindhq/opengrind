def smallest_string_with_swaps(s: str, pairs: list[list[int]]) -> str:
    # Keep swapping along the given pairs whenever that brings a smaller letter forward.
    chars = list(s)
    changed = True
    while changed:
        changed = False
        for a, b in pairs:
            lo, hi = min(a, b), max(a, b)
            if chars[hi] < chars[lo]:
                chars[lo], chars[hi] = chars[hi], chars[lo]
                changed = True
    return "".join(chars)
