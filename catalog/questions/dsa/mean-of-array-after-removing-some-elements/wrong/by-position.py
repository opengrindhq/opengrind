def trim_mean(arr):
    # Wrong on purpose: drops the ends by position, without sorting.
    cut = len(arr) // 20
    kept = arr[cut:len(arr) - cut]
    return sum(kept) / len(kept)
