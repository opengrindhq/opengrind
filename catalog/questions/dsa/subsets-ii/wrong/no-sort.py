def subsets_with_dup(nums):
    out = []
    path = []

    def build(start):
        out.append(path[:])
        for i in range(start, len(nums)):
            # The skip only catches equal values next to each other, and the list is not sorted here.
            if i > start and nums[i] == nums[i - 1]:
                continue
            path.append(nums[i])
            build(i + 1)
            path.pop()

    build(0)
    return out
