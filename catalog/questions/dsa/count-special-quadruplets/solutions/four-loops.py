def count_quadruplets(nums: list[int]) -> int:
    n = len(nums)
    total = 0
    for a in range(n):
        for b in range(a + 1, n):
            for c in range(b + 1, n):
                for d in range(c + 1, n):
                    first_three = nums[a] + nums[b] + nums[c]
                    if first_three == nums[d]:
                        total += 1
    return total
