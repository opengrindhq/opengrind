def min_swaps_to_maximize_last(nums1: list[int], nums2: list[int]) -> int:
    n = len(nums1)
    best = -1
    # Each number below 2^n is one set of swaps: its bit i says whether index i is swapped.
    for chosen in range(2 ** n):
        arr1, arr2 = nums1[:], nums2[:]
        swaps = 0
        for i in range(n):
            if chosen >> i & 1:
                arr1[i], arr2[i] = arr2[i], arr1[i]
                swaps += 1
        big1, big2 = max(arr1), max(arr2)
        works = arr1[n - 1] == big1 and arr2[n - 1] == big2
        if works and (best < 0 or swaps < best):
            best = swaps
    return best
