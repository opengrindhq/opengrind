def count_good(nums: list[int], k: int) -> int:
    total = 0
    for right in range(len(nums)):
        counts = {}  # how often each value appears in nums[left..right]
        pairs = 0  # equal pairs in nums[left..right]
        found = 0
        for left in range(right, -1, -1):
            copies = counts.get(nums[left], 0)
            pairs += copies  # this number pairs with each copy already inside
            counts[nums[left]] = copies + 1
            if pairs >= k:
                found += 1
        total += found
    return total
