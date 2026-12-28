def sort_odd_even(nums: list[int]) -> None:
    n = len(nums)
    odd_end = 0
    for i in range(n):
        num = nums[i]
        if num % 2 == 1:
            nums[odd_end], nums[i] = num, nums[odd_end]
            odd_end += 1

    # Odd values fill the places before odd_end, and even values the rest.
    odds = sorted(nums[:odd_end], reverse=True)
    evens = sorted(nums[odd_end:])
    nums[:odd_end] = odds
    nums[odd_end:] = evens
