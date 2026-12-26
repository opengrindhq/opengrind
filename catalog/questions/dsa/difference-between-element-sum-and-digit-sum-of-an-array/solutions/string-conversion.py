def difference_of_sum(nums: list[int]) -> int:
    elem_sum = sum(nums)
    digit_sum = 0
    for x in nums:
        digits = str(x)
        for ch in digits:
            digit_sum += int(ch)
    return abs(elem_sum - digit_sum)
