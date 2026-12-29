def minimum_operations(nums: list[int], target: list[int]) -> int:
    n = len(nums)
    total = 0
    prev = 0  # before the first entry nothing has to move
    for i in range(n + 1):
        # How far this entry must move. Past the last entry nothing has to move, so the need is zero again.
        need = target[i] - nums[i] if i < n else 0
        change = abs(need - prev)
        total += change
        prev = need
    # One move takes at most two off the total, and there is always a move that takes two.
    return total // 2
