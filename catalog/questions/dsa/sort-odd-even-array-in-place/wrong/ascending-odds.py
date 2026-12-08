def sort_odd_even(nums: list[int]) -> None:
    # Wrong on purpose: the odd values come out in ascending order instead of descending.
    odds = sorted(x for x in nums if x % 2 == 1)
    evens = sorted(x for x in nums if x % 2 == 0)
    nums[:] = odds + evens
