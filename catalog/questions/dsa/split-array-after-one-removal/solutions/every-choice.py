def can_split_after_removal(nums: list[int]) -> bool:
    n = len(nums)
    for r in range(n):
        kept = nums[:r] + nums[r + 1:]
        sums = []  # sums[i]: the sum of the first i + 1 values kept
        running = 0
        for value in kept:
            running += value
            sums.append(running)
        rest = running
        for size in range(1, n - 1):  # the first part holds this many values
            first = sums[size - 1]
            second = rest - first
            if first == second:
                return True
    return False
