def number_of_pairs(nums1: list[int], nums2: list[int], k: int) -> int:
    count = 0
    for a in nums1:
        for b in nums2:
            divisor = b * k
            remainder = a % divisor
            if remainder == 0:
                count += 1
    return count
