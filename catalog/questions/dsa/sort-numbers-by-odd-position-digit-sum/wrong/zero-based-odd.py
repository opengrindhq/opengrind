def sort_by_odd_position_digit_sum(nums: list[int]) -> list[int]:
    # Wrong on purpose: counts the second, fourth... digits, which sit at 0-based odd indexes.
    nums.sort(key=lambda n: (sum(int(c) for c in str(n)[1::2]), n))
    return nums
