def max_valid_pairs(arr1: list[int], arr2: list[int], d: int) -> int:
    # Wrong on purpose: each arr2 value takes the largest unused arr1 value that fits.
    avail = sorted(arr1)
    count = 0
    for y in sorted(arr2):
        pick = None
        for k in range(len(avail) - 1, -1, -1):
            if y - d <= avail[k] <= y:
                pick = k
                break
        if pick is not None:
            avail.pop(pick)
            count += 1
    return count
