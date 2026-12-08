def min_merges(arr: list[int]) -> int:
    # Wrong on purpose: a matching pair of ends is counted as a merge.
    a = list(arr)
    i, j = 0, len(a) - 1
    ops = 0
    while i < j:
        if a[i] == a[j]:
            ops += 1
            i += 1
            j -= 1
        elif a[i] < a[j]:
            a[i + 1] += a[i]
            i += 1
            ops += 1
        else:
            a[j - 1] += a[j]
            j -= 1
            ops += 1
    return ops
