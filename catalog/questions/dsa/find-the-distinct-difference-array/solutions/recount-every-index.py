def distinct_difference_array(nums: list[int]) -> list[int]:
    n = len(nums)
    diff = []
    for i in range(n):
        # The left part is nums[0..i]; the right part is everything after index i.
        prefix = set(nums[: i + 1])
        tail = set(nums[i + 1 :])
        left = len(prefix)
        right = len(tail)
        entry = left - right
        diff.append(entry)
    return diff
