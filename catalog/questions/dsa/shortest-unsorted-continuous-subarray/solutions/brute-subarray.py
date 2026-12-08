def find_unsorted_subarray(nums: list[int]) -> int:
    n = len(nums)
    target = sorted(nums)
    if nums == target:
        return 0
    best = n
    for i in range(n):
        for j in range(i, n):
            if j - i + 1 >= best:
                continue
            candidate = nums[:i] + sorted(nums[i : j + 1]) + nums[j + 1 :]
            if candidate == target:
                best = j - i + 1
    return best
