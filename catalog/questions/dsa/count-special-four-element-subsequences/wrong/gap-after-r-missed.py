def number_of_subsequences(nums: list[int]) -> int:
    n = len(nums)
    left_tally = {}
    total = 0
    for r in range(n):
        right = {}
        # Slip: the fourth index may sit right after the third.
        for s in range(r + 1, n):
            key = nums[s] / nums[r]
            right[key] = right.get(key, 0) + 1
        for key, count in right.items():
            total += left_tally.get(key, 0) * count
        q = r - 1
        for p in range(q - 1):
            key = nums[p] / nums[q]
            left_tally[key] = left_tally.get(key, 0) + 1
    return total
