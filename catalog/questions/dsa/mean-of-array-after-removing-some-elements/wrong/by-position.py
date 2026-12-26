def trim_mean(arr):
    # Wrong on purpose: removes the ends by place in the given list, without sorting.
    cut = len(arr) // 20
    kept = arr[cut:len(arr) - cut]
    return sum(kept) / len(kept)
