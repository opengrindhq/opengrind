def find_length_of_l_c_i_s(nums: list[int]) -> int:
    best = 1
    for start in range(len(nums)):
        end = start + 1
        while end < len(nums) and nums[end] > nums[end - 1]:
            end += 1
        length = end - start
        best = max(best, length)
    return best
