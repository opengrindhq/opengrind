def find_max_min_duplicates(nums: list[int]) -> list[list[int]]:
    # Wrong on purpose: a repeat only counts when a value equals the one just before it.
    duplicates = []
    for i in range(1, len(nums)):
        if nums[i] == nums[i - 1] and nums[i] not in duplicates:
            duplicates.append(nums[i])
    return [[max(nums), min(nums)], sorted(duplicates)]
