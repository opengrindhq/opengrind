def minimum_operations(nums: list[int]) -> int:
    seen = set()
    start = len(nums)
    for i in range(len(nums) - 1, -1, -1):
        if nums[i] in seen:
            break
        seen.add(nums[i])
        start = i
    # Every step removes three elements, so round the count of elements to remove up to whole steps.
    return (start + 2) // 3
