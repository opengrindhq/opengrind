def wiggle_sort(nums):
    out = list(nums)
    for i in range(len(out) - 1):
        left, right = out[i], out[i + 1]
        valley = i % 2 == 0
        if (valley and left > right) or (not valley and left < right):
            out[i], out[i + 1] = right, left
    return out
