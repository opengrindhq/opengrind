def max_non_overlapping(nums: list[int], target: int) -> int:
    # The first position after the last pick. Nothing before it can be used again.
    free = 0
    count = 0
    for end in range(len(nums)):
        total = 0
        for start in range(end, free - 1, -1):
            total += nums[start]
            if total == target:
                count += 1
                free = end + 1
                break
    return count
