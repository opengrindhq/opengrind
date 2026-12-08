def kth_smallest(mat, k):
    sums = [0]
    for row in mat:
        # Only the k smallest sums so far can lead to the k smallest overall, so keep just those.
        sums = sorted(s + x for s in sums for x in row)[:k]
    return sums[k - 1]
