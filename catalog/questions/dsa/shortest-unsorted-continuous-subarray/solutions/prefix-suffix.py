def find_unsorted_subarray(nums: list[int]) -> int:
    n = len(nums)
    right = -1
    biggest = nums[0]
    for i in range(n):
        if nums[i] < biggest:
            right = i
        biggest = max(biggest, nums[i])
    if right == -1:
        return 0

    left = -1
    smallest = nums[n - 1]
    for i in range(n - 1, -1, -1):
        if nums[i] > smallest:
            left = i
        smallest = min(smallest, nums[i])
    return right - left + 1
