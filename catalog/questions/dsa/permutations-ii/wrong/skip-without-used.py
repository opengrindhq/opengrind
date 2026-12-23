def permute_unique(nums):
    # Wrong on purpose: every repeated value is skipped, even when its earlier copy is in use.
    nums = sorted(nums)
    used = [False] * len(nums)
    current = []
    result = []

    def backtrack():
        if len(current) == len(nums):
            result.append(current[:])
            return
        for i in range(len(nums)):
            if used[i]:
                continue
            repeat = i > 0 and nums[i] == nums[i - 1]
            if repeat:
                continue
            used[i] = True
            current.append(nums[i])
            backtrack()
            current.pop()
            used[i] = False

    backtrack()
    return result
