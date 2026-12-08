def wiggle_sort(nums):
    out = list(nums)
    for i in range(len(out) - 1):
        if i % 2 == 0 and out[i] > out[i + 1]:
            out[i], out[i + 1] = out[i + 1], out[i]
        elif i % 2 == 1 and out[i] < out[i + 1]:
            out[i], out[i + 1] = out[i + 1], out[i]
    return out
