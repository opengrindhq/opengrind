def subsets_with_dup(nums):
    nums = sorted(nums)
    out = []
    path = []

    def build(start):
        out.append(path[:])
        for i in range(start, len(nums)):
            # Equal values are next to each other, so a repeat at this level would start the same subset again.
            if i > start and nums[i] == nums[i - 1]:
                continue
            path.append(nums[i])
            build(i + 1)
            path.pop()

    build(0)
    return out
