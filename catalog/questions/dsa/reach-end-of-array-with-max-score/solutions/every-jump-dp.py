def find_maximum_score(nums: list[int]) -> int:
    n = len(nums)
    best = [0] * n
    for j in range(1, n):
        best[j] = max(best[i] + (j - i) * nums[i] for i in range(j))
    return best[n - 1]
