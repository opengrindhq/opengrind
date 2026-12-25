def min_merges(arr: list[int]) -> int:
    # Wrong on purpose: an equal pair of ends is counted as a merge.
    a = list(arr)
    i, j = 0, len(a) - 1
    ops = 0
    while i < j:
        first = a[i]
        last = a[j]
        if first == last:
            ops += 1
            i += 1
            j -= 1
        elif first < last:
            a[i + 1] += first
            i += 1
            ops += 1
        else:
            a[j - 1] += last
            j -= 1
            ops += 1
    return ops
