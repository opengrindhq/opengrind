def repeated_range_sums(nums: list[int], queries: list[list[int]]) -> list[int]:
    MOD = 10**9 + 7
    n = len(nums)
    answers = []
    for l, r in queries:
        total = 0
        for pos in range(l, r + 1):
            total += nums[(pos - 1) % n]
        answers.append(total % MOD)
    return answers
