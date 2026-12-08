def smallest_string_with_swaps(s: str, pairs: list[list[int]]) -> str:
    # One sweep over the pairs in the order given.
    chars = list(s)
    for a, b in pairs:
        lo, hi = min(a, b), max(a, b)
        if chars[hi] < chars[lo]:
            chars[lo], chars[hi] = chars[hi], chars[lo]
    return "".join(chars)
