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
    for j in range(n - 1, -1, -1):
        if nums[j] > smallest:
            left = j
        smallest = min(smallest, nums[j])
    return right - left + 1
