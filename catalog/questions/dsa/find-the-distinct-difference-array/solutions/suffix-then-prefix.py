def distinct_difference_array(nums: list[int]) -> list[int]:
    n = len(nums)
    # suffix[j] is the number of distinct values in nums[j:]; suffix[n] is the empty tail.
    suffix = [0] * (n + 1)
    seen = set()
    for j in range(n - 1, -1, -1):
        seen.add(nums[j])
        suffix[j] = len(seen)
    diff = []
    prefix = set()
    for i in range(n):
        prefix.add(nums[i])
        left = len(prefix)
        right = suffix[i + 1]
        entry = left - right
        diff.append(entry)
    return diff
