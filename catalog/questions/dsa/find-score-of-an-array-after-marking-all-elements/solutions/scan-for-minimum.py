def find_score(nums: list[int]) -> int:
    n = len(nums)
    marked = [False] * n
    score = 0
    while not all(marked):
        best = -1
        for i in range(n):
            if not marked[i] and (best == -1 or nums[i] < nums[best]):
                best = i
        score += nums[best]
        for j in range(max(0, best - 1), min(n, best + 2)):
            marked[j] = True
    return score
