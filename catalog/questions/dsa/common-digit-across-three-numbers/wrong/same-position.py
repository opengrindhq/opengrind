def common_digit(a: int, b: int, c: int) -> int:
    # Wrong on purpose: only digits in the same place count.
    sa, sb, sc = str(a), str(b), str(c)
    for i in range(3):
        if sa[i] == sb[i] == sc[i]:
            return int(sa[i])
    return -1
