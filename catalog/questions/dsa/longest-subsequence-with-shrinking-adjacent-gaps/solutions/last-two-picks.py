def longest_shrinking_subsequence(nums: list[int]) -> int:
    n = len(nums)
    # length[i][j]: longest chain whose last two picks are positions i and j.
    length = [[0] * n for _ in range(n)]
    answer = min(n, 2)
    for j in range(n):
        for i in range(j):
            gap = abs(nums[j] - nums[i])
            chain = 2
            for k in range(i):
                if abs(nums[i] - nums[k]) >= gap:
                    chain = max(chain, length[k][i] + 1)
            length[i][j] = chain
            answer = max(answer, chain)
    return answer
