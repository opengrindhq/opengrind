def _sort_piece(a, lo, hi):
    while lo < hi:
        pivot = a[hi]
        i = lo
        for j in range(lo, hi):
            if a[j] < pivot:
                a[i], a[j] = a[j], a[i]
                i += 1
        a[i], a[hi] = a[hi], a[i]
        before = i - lo
        after = hi - i
        # Recurse into the smaller side so the depth stays near log n; loop over the larger side.
        if before < after:
            _sort_piece(a, lo, i - 1)
            lo = i + 1
        else:
            _sort_piece(a, i + 1, hi)
            hi = i - 1


def quick_sort(nums: list[int]) -> list[int]:
    a = list(nums)
    _sort_piece(a, 0, len(a) - 1)
    return a
