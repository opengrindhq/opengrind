def wiggle_sort(nums):
    out = sorted(nums)
    for i in range(1, len(out) - 1, 2):
        left, right = out[i], out[i + 1]
        out[i], out[i + 1] = right, left
    return out
