def binary_insertion_sort(values: list[int]) -> list[int]:
    a = list(values)
    for i in range(1, len(a)):
        x = a[i]
        lo, hi = 0, i
        while lo < hi:
            mid = (lo + hi) // 2
            if a[mid] <= x:
                lo = mid + 1
            else:
                hi = mid
        a.pop(i)
        a.insert(lo, x)
    return a
