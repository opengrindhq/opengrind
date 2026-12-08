def longest_mountain(arr):
    # Wrong on purpose: any run of steps counts, even one with no peak.
    best = 0
    up = down = 0
    for i in range(1, len(arr)):
        if arr[i] > arr[i - 1]:
            if down:
                up = down = 0
            up += 1
        elif arr[i] < arr[i - 1]:
            down += 1
        else:
            up = down = 0
        best = max(best, up + down + 1)
    return best
