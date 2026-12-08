def wiggle_sort(nums):
    out = sorted(nums)
    for i in range(1, len(out) - 1, 2):
        out[i], out[i + 1] = out[i + 1], out[i]
    return out
