from bisect import bisect_right


def number_of_pairs(nums1, nums2, diff):
    ordered = []  # the gaps of the earlier positions, kept sorted
    count = 0
    for j in range(len(nums1)):
        gap = nums1[j] - nums2[j]
        bound = gap + diff
        fits = bisect_right(ordered, bound)  # how many earlier gaps are at most the bound
        count += fits
        place = bisect_right(ordered, gap)
        ordered.insert(place, gap)
    return count
