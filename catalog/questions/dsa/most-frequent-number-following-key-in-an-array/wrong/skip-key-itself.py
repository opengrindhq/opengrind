def most_frequent(nums: list[int], key: int) -> int:
    # Wrong on purpose: never lets the key count as its own follower.
    counts = {}
    for i in range(len(nums) - 1):
        if nums[i] == key and nums[i + 1] != key:
            counts[nums[i + 1]] = counts.get(nums[i + 1], 0) + 1
    return max(counts, key=counts.get, default=-1)
