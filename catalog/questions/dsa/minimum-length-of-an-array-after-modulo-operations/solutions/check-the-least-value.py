def min_final_length(nums: list[int]) -> int:
    least = min(nums)
    copies = 0
    for x in nums:
        left = x % least
        # A remainder is less than every value here, so it can clear the whole list by itself.
        if left:
            return 1
        if x == least:
            copies += 1
    # Every value is a multiple of the least one, so only its copies matter: they pair up.
    return (copies + 1) // 2
