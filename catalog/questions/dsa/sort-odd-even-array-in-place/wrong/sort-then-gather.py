def sort_odd_even(nums: list[int]) -> None:
    # Wrong on purpose: the swaps that gather the odd values undo the order of the even ones.
    nums.sort()
    odd_end = 0
    for i in range(len(nums)):
        num = nums[i]
        if num % 2 == 1:
            nums[odd_end], nums[i] = num, nums[odd_end]
            odd_end += 1
    nums[:odd_end] = nums[:odd_end][::-1]
    evens = nums[odd_end:]  # out of order now
