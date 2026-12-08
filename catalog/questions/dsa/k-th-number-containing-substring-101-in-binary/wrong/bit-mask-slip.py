def kth_special(l: int, r: int, k: int) -> int:
    # Wrong on purpose: reads the pattern as bits 0 and 2 both set, ignoring the middle bit.
    found = 0
    for x in range(l, r + 1):
        if (x & 5) == 5:
            found += 1
            if found == k:
                return x
    return -1
