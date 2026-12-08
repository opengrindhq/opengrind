def min_final_length(nums: list[int]) -> int:
    least = min(nums)
    # A value that leaves a remainder can keep shrinking the list until one value is left.
    if any(x % least for x in nums):
        return 1
    # Every value is a multiple of the least one, so only its copies matter: they pair up.
    return (nums.count(least) + 1) // 2
