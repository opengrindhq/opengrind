def number_of_subsequences(nums: list[int]) -> int:
    n = len(nums)
    left_tally = {}
    total = 0
    for r in range(n):
        # Quotients nums[s] / nums[r] for every s at least two places after r.
        right = {}
        for s in range(r + 2, n):
            key = nums[s] / nums[r]
            right[key] = right.get(key, 0) + 1
        for key, count in right.items():
            total += left_tally.get(key, 0) * count
        # The next r needs the left picks for q = r - 1 (p at most q - 2) in the tally.
        q = r - 1
        for p in range(q - 1):
            key = nums[p] / nums[q]
            left_tally[key] = left_tally.get(key, 0) + 1
    return total
