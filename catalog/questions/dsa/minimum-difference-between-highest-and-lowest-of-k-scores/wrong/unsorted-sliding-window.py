def minimum_difference(nums: list[int], k: int) -> int:
    # Wrong on purpose: measures k scores in a row without sorting nums first.
    if k <= 1:
        return 0
    best = float("inf")
    for i in range(len(nums) - k + 1):
        group = nums[i : i + k]
        spread = max(group) - min(group)
        best = min(best, spread)
    return int(best)
