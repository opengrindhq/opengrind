def wiggle_sort(nums):
    out = list(nums)
    for i in range(0, len(out) - 1, 2):
        if out[i] > out[i + 1]:
            out[i], out[i + 1] = out[i + 1], out[i]
    return out
