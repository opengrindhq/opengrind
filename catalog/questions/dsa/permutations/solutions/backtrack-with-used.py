def permute(nums):
    answer = []
    extend(nums, [False] * len(nums), [], answer)
    return answer


def extend(nums, used, path, result):
    if len(path) == len(nums):
        result.append(path[:])  # a copy, since path itself keeps changing
        return
    for i, value in enumerate(nums):
        if not used[i]:
            used[i] = True
            path.append(value)
            extend(nums, used, path, result)
            freed = path.pop()  # undone, so the next try starts from the same list
            used[i] = False
