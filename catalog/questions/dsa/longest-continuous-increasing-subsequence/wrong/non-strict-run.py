def find_length_of_l_c_i_s(nums: list[int]) -> int:
    best = 1
    run = 1
    for i in range(1, len(nums)):
        if nums[i] >= nums[i - 1]:
            run += 1
        else:
            run = 1
        best = max(best, run)
    return best
