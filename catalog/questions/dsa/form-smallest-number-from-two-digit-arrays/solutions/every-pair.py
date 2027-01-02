def min_number(nums1: list[int], nums2: list[int]) -> int:
    best = 100  # larger than any two-digit number
    for digit1 in nums1:
        for digit2 in nums2:
            if digit1 == digit2:
                number = digit1
            else:
                number = min(digit1, digit2) * 10 + max(digit1, digit2)
            best = min(best, number)
    return best
