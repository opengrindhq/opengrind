def added_integer(nums1: list[int], nums2: list[int]) -> int:
    target = sorted(nums2)
    for value in nums2:
        x = value - nums1[0]  # the shift that turns nums1[0] into this value
        shifted = [number + x for number in nums1]
        if sorted(shifted) == target:
            return x
    return 0  # never reached: the input always has an answer
