def minimum_added_integer(nums1: list[int], nums2: list[int]) -> int:
    # Wrong on purpose: returns the first shift that works, which is the largest one.
    a = sorted(nums1)
    b = sorted(nums2)
    for i in range(3):
        x = b[0] - a[i]
        j = 0
        for v in a:
            if j < len(b) and v + x == b[j]:
                j += 1
        if j == len(b):
            return x
    return 0
