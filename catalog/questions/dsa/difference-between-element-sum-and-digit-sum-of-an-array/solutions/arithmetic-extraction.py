def difference_of_sum(nums: list[int]) -> int:
    elem_sum = 0
    digit_sum = 0
    for x in nums:
        elem_sum += x
        val = x
        while val > 0:
            digit = val % 10
            digit_sum += digit
            val //= 10
    return abs(elem_sum - digit_sum)
