def number_of_subsequences(nums: list[int]) -> int:
    n = len(nums)
    count = 0
    for p in range(n):
        for q in range(p + 2, n):
            for r in range(q + 2, n):
                for s in range(r + 2, n):
                    outer = nums[p] * nums[r]
                    inner = nums[q] * nums[s]
                    if outer == inner:
                        count += 1
    return count
