def longest_mountain(arr):
    best = 0
    up = down = 0
    for i in range(1, len(arr)):
        if arr[i] > arr[i - 1]:
            if down:
                # A new climb after a fall: the old mountain is over.
                up = down = 0
            up += 1
        elif arr[i] < arr[i - 1] and up:
            down += 1
            best = max(best, up + down + 1)
        else:
            # A flat step breaks every piece.
            up = down = 0
    return best
