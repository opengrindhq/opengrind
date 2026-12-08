def trim_mean(arr):
    # Wrong on purpose: drops only one value from each end, whatever the length.
    ordered = sorted(arr)
    kept = ordered[1:-1]
    return sum(kept) / len(kept)
