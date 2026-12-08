def most_frequent(nums: list[int], key: int) -> int:
    counts = {}
    for i in range(len(nums) - 1):
        if nums[i] == key:
            counts[nums[i + 1]] = counts.get(nums[i + 1], 0) + 1
    return max(counts, key=counts.get)
