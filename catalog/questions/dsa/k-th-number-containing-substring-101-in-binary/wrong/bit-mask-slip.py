def kth_special(l: int, r: int, k: int) -> int:
    # Wrong on purpose: asks only whether the first and third of the last three digits are 1.
    found = 0
    for x in range(l, r + 1):
        if (x & 5) == 5:
            found += 1
            if found == k:
                return x
    return -1
