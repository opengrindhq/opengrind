def wiggle_sort(nums):
    out = list(nums)
    for i in range(0, len(out) - 1, 2):
        left, right = out[i], out[i + 1]
        if left > right:
            out[i], out[i + 1] = right, left
    return out
