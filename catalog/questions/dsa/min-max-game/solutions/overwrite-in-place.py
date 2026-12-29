def min_max_game(nums: list[int]) -> int:
    pairs = len(nums)
    while pairs > 1:
        pairs //= 2
        for i in range(pairs):
            left, right = nums[2 * i], nums[2 * i + 1]
            parity = i % 2
            nums[i] = min(left, right) if parity == 0 else max(left, right)
    return nums[0]
