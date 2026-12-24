def find_length_of_l_c_i_s(nums: list[int]) -> int:
    best = 1
    start = 0
    for i in range(1, len(nums)):
        first = nums[start]
        value = nums[i]
        if value > first:
            best = max(best, i - start + 1)
        else:
            start = i
    return best
