def permute_unique(nums):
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
            # An equal value just before this one, still unused, means this branch was already tried.
            repeat = i > 0 and nums[i] == nums[i - 1] and not used[i - 1]
            if repeat:
                continue
            used[i] = True
            current.append(nums[i])
            backtrack()
            current.pop()
            used[i] = False

    backtrack()
    return result
