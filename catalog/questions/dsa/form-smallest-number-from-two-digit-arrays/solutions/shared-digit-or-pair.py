def min_number(nums1: list[int], nums2: list[int]) -> int:
    in_first = set(nums1)
    in_second = set(nums2)
    for digit in range(1, 10):
        if digit in in_first and digit in in_second:
            return digit  # one digit beats any two-digit number
    smallest1 = min(nums1)
    smallest2 = min(nums2)
    tens = min(smallest1, smallest2)
    ones = max(smallest1, smallest2)
    return tens * 10 + ones
