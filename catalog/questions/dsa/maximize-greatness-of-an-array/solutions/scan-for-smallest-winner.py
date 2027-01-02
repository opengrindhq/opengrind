def maximize_greatness(nums: list[int]) -> int:
    used = [False] * len(nums)
    wins = 0
    for target in nums:
        best = -1  # index of the smallest unused value that beats target
        for j, value in enumerate(nums):
            if not used[j] and value > target and (best == -1 or value < nums[best]):
                best = j
        if best != -1:
            used[best] = True
            wins += 1
    return wins
