def count_quadruplets(nums: list[int]) -> int:
    # Wrong on purpose: counts distinct groups of numbers, so the same numbers at other positions count once.
    found = set()
    n = len(nums)
    for a in range(n):
        for b in range(a + 1, n):
            for c in range(b + 1, n):
                for d in range(c + 1, n):
                    if nums[a] + nums[b] + nums[c] == nums[d]:
                        found.add((nums[a], nums[b], nums[c], nums[d]))
    return len(found)
