def solve_queries(nums: list[int], queries: list[int]) -> list[int]:
    n = len(nums)
    answers = []
    for q in queries:
        best = -1
        for j in range(n):
            if j == q or nums[j] != nums[q]:
                continue
            straight = abs(j - q)
            around = n - straight
            gap = min(straight, around)
            if best == -1 or gap < best:
                best = gap
        answers.append(best)
    return answers
