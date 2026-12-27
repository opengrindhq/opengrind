def max_diff(num: int) -> int:
    s = str(num)
    high = low = s
    # Largest: the first digit that is not 9 becomes 9, everywhere it appears.
    for i, up in enumerate(s):
        if up != "9":
            high = s.replace(up, "9")
            break
    # Smallest: a leading digit that is not 1 becomes 1; otherwise the first digit that is neither 0 nor 1 becomes 0.
    for j, down in enumerate(s):
        if j == 0 and down != "1":
            low = s.replace(down, "1")
            break
        if down not in "01":
            low = s.replace(down, "0")
            break
    gap = int(high) - int(low)
    return gap
