def max_diff(num: int) -> int:
    s = str(num)
    # Largest: the first digit that is not 9 becomes 9, everywhere it appears.
    t = next((c for c in s if c != "9"), None)
    high = int(s.replace(t, "9")) if t else num
    # Smallest: a leading digit that is not 1 becomes 1; otherwise the first digit that is neither 0 nor 1 becomes 0.
    if s[0] != "1":
        low = int(s.replace(s[0], "1"))
    else:
        u = next((c for c in s if c not in "01"), None)
        low = int(s.replace(u, "0")) if u else num
    return high - low
