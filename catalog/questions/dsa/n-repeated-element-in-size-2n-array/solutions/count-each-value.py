def repeated_n_times(nums: list[int]) -> int:
    for i, x in enumerate(nums):
        count = nums.count(x)  # reads the whole array
        if count > 1:
            return x
    return -1
