def kth_smallest(mat, k):
    sums = [0]
    for row in mat:
        sums = sorted(set(s + x for s in sums for x in row))[:k]
    return sums[k - 1]
