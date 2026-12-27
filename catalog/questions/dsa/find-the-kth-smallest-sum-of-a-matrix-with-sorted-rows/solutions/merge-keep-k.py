def kth_smallest(mat, k):
    sums = [0]
    for row in mat:
        merged = [s + x for s in sums for x in row]
        # Only the k smallest sums so far can lead to the k smallest overall, so keep just those.
        sums = sorted(merged)[:k]
    return sums[k - 1]
