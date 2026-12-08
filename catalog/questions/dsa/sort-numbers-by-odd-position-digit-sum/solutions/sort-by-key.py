def sort_by_odd_position_digit_sum(nums: list[int]) -> list[int]:
    nums.sort(key=lambda n: (sum(int(c) for c in str(n)[::2]), n))
    return nums
