def sort_odd_even(nums: list[int]) -> None:
    odd_end = 0
    for i in range(len(nums)):
        if nums[i] % 2 == 1:
            nums[odd_end], nums[i] = nums[i], nums[odd_end]
            odd_end += 1
    nums[:odd_end] = sorted(nums[:odd_end], reverse=True)
    nums[odd_end:] = sorted(nums[odd_end:])
