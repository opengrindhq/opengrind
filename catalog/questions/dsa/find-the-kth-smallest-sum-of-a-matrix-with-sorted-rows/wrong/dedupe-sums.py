def kth_smallest(mat, k):
    sums = [0]
    for row in mat:
        merged = [s + x for s in sums for x in row]
        sums = sorted(set(merged))[:k]
    return sums[k - 1]
