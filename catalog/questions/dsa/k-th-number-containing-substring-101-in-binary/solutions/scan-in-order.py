def kth_special(l: int, r: int, k: int) -> int:
    found = 0
    for x in range(l, r + 1):
        if '101' in bin(x):
            found += 1
            if found == k:
                return x
    return -1
