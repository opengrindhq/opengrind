def difference_of_sum(nums: list[int]) -> int:
    elem_sum = sum(nums)
    digit_sum = 0
    for x in nums:
        if x >= 10:
            val = x
            while val > 0:
                digit = val % 10
                digit_sum += digit
                val //= 10
    return abs(elem_sum - digit_sum)
