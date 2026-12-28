def ways_to_make_fair(nums: list[int]) -> int:
    total_even = sum(nums[0::2])
    total_odd = sum(nums[1::2])
    left_even = 0
    left_odd = 0
    count = 0
    for i, value in enumerate(nums):
        # Values after position i move one place left, so their even and odd roles swap.
        right_even = total_even - left_even - (value if i % 2 == 0 else 0)
        right_odd = total_odd - left_odd - (value if i % 2 == 1 else 0)
        even_sum = left_even + right_odd
        odd_sum = left_odd + right_even
        if even_sum == odd_sum:
            count += 1
        if i % 2 == 0:
            left_even += value
        else:
            left_odd += value
    return count
