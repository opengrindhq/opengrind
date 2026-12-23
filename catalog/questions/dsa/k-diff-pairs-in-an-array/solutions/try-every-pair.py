def find_pairs(nums: list[int], k: int) -> int:
    pairs: set[tuple[int, int]] = set()
    for i in range(len(nums) - 1):
        for j in range(i + 1, len(nums)):
            low = min(nums[i], nums[j])
            high = max(nums[i], nums[j])
            gap = high - low
            if gap == k:
                # Smaller value first, so a repeat is the same entry and the set drops it.
                pairs.add((low, high))
    return len(pairs)
