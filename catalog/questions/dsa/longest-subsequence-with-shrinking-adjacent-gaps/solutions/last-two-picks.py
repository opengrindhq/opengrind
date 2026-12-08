def longest_shrinking_subsequence(nums: list[int]) -> int:
    n = len(nums)
    # length[i][j]: longest chain whose last two picks are positions i and j.
    length = [[0] * n for _ in range(n)]
    answer = min(n, 2)
    for j in range(n):
        for i in range(j):
            gap = abs(nums[j] - nums[i])
            length[i][j] = 2
            for k in range(i):
                if abs(nums[i] - nums[k]) >= gap:
                    length[i][j] = max(length[i][j], length[k][i] + 1)
            answer = max(answer, length[i][j])
    return answer
