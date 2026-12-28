def max_value_after_reverse(nums: list[int]) -> int:
    n = len(nums)
    best = 0
    for left in range(n):
        for right in range(left, n):
            turned = nums[:left] + nums[left:right + 1][::-1] + nums[right + 1:]
            gaps = [abs(turned[i] - turned[i + 1]) for i in range(n - 1)]
            score = sum(gaps)
            best = max(best, score)
    return best
