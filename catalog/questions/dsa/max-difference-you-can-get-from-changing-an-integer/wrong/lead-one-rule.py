def max_diff(num: int) -> int:
    # Wrong on purpose: with a leading 1, the smallest result lowers the first digit that is not 1, even a 0.
    s = str(num)
    t = next((c for c in s if c != "9"), None)
    high = int(s.replace(t, "9")) if t else num
    if s[0] != "1":
        low = int(s.replace(s[0], "1"))
    else:
        u = next((c for c in s if c != "1"), None)
        low = int(s.replace(u, "0")) if u else num
    return high - low
