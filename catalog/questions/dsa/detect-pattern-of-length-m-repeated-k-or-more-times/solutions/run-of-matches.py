def contains_pattern(arr, m, k):
    # A block of m values repeated k times is a stretch of m times (k - 1) positions where each value
    # equals the one m places ahead.
    needed = m * (k - 1)
    run = 0
    for i in range(len(arr) - m):
        ahead = i + m
        if arr[i] == arr[ahead]:
            run += 1
            if run >= needed:
                return True
        else:
            run = 0
    return False
