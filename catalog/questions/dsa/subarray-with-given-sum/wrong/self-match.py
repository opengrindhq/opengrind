def subarray_with_given_sum(nums: list[int], target: int) -> list[int]:
    first_seen = {0: 0}
    total = 0
    for end, value in enumerate(nums):
        total += value
        first_seen.setdefault(total, end + 1)
        if total - target in first_seen:
            return [first_seen[total - target], end]
    return [-1, -1]
