def subsets_with_dup(nums):
    nums = sorted(nums)
    out = []
    path = []

    def build(start):
        out.append(path[:])
        for i in range(start, len(nums)):
            # Slip: the check should only apply within one level, but here it also skips the first choice.
            if i > 0 and nums[i] == nums[i - 1]:
                continue
            path.append(nums[i])
            build(i + 1)
            path.pop()

    build(0)
    return out
