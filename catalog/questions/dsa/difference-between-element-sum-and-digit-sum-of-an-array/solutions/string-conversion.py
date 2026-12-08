def difference_of_sum(nums: list[int]) -> int:
    elem_sum = sum(nums)
    digit_sum = sum(int(ch) for x in nums for ch in str(x))
    return abs(elem_sum - digit_sum)
