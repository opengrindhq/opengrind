def difference_of_sum(nums: list[int]) -> int:
    elem_sum = sum(nums)
    digit_sum = 0
    for x in nums:
        digit_sum += sum(int(d) for d in set(str(x)))
    return abs(elem_sum - digit_sum)
