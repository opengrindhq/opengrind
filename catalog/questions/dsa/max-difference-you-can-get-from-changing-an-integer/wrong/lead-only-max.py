def max_diff(num: int) -> int:
    # Wrong on purpose: the largest result only ever changes the leading digit.
    s = str(num)
    high = int(s.replace(s[0], "9")) if s[0] != "9" else num
    if s[0] != "1":
        low = int(s.replace(s[0], "1"))
    else:
        u = next((c for c in s if c not in "01"), None)
        low = int(s.replace(u, "0")) if u else num
    return high - low
