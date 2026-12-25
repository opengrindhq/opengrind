def array_pair_sum(nums: list[int]) -> int:
    ordered = sorted(nums)
    total = 0
    for i in range(0, len(ordered), 2):
        smaller = ordered[i]
        total += smaller
    return total
