def ways_to_make_fair(nums: list[int]) -> int:
    # Wrong on purpose: the values after the removed one keep their even or odd role.
    total_even = sum(nums[0::2])
    total_odd = sum(nums[1::2])
    left_even = 0
    left_odd = 0
    count = 0
    for i, value in enumerate(nums):
        right_even = total_even - left_even - (value if i % 2 == 0 else 0)
        right_odd = total_odd - left_odd - (value if i % 2 == 1 else 0)
        even_sum = left_even + right_even
        odd_sum = left_odd + right_odd
        if even_sum == odd_sum:
            count += 1
        if i % 2 == 0:
            left_even += value
        else:
            left_odd += value
    return count
