def min_subsequence(nums: list[int]) -> list[int]:
    total = sum(nums)
    picked = []
    running = 0
    for value in sorted(nums, reverse=True):
        picked.append(value)
        running += value
        if running >= total - running:
            break
    return picked
