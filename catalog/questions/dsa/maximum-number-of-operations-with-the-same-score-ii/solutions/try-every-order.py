def max_operations(nums):
    def most_from(left, right, score):
        if right - left + 1 < 2:
            return 0
        best = 0
        if nums[left] + nums[left + 1] == score:
            best = max(best, 1 + most_from(left + 2, right, score))
        if nums[right - 1] + nums[right] == score:
            best = max(best, 1 + most_from(left, right - 2, score))
        if nums[left] + nums[right] == score:
            best = max(best, 1 + most_from(left + 1, right - 1, score))
        return best

    n = len(nums)
    scores = {nums[0] + nums[1], nums[-2] + nums[-1], nums[0] + nums[-1]}
    return max(most_from(0, n - 1, score) for score in scores)
