def permute(nums):
    result = []
    path = []
    used = [False] * len(nums)

    def extend():
        if len(path) == len(nums):
            result.append(path[:])
            return
        for i, value in enumerate(nums):
            if not used[i]:
                used[i] = True
                path.append(value)
                extend()
                path.pop()
                used[i] = False

    extend()
    return result
