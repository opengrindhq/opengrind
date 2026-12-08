def quick_sort(nums: list[int]) -> list[int]:
    def sort(a, lo, hi):
        if lo >= hi:
            return
        pivot = a[hi]
        i = lo
        for j in range(lo, hi):
            if a[j] < pivot:
                a[i], a[j] = a[j], a[i]
                i += 1
        a[i], a[hi] = a[hi], a[i]
        sort(a, lo, i - 1)

    a = list(nums)
    sort(a, 0, len(a) - 1)
    return a
