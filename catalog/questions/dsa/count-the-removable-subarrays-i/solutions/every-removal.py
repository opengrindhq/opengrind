def incremovable_subarray_count(nums: list[int]) -> int:
    n = len(nums)
    count = 0
    # Take out nums[l..r] for every l and r, join the rest, and check that it rises all the way.
    for l in range(n):
        found = 0
        for r in range(l, n):
            rest = nums[:l] + nums[r + 1:]
            rises = True
            for i in range(1, len(rest)):
                if rest[i - 1] >= rest[i]:
                    rises = False
                    break
            if rises:
                found += 1
        count += found
    return count
