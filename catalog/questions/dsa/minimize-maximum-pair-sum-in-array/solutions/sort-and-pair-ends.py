def min_pair_sum(nums: list[int]) -> int:
    ordered = sorted(nums)
    n = len(ordered)
    half = n // 2
    best = 0
    for i in range(half):
        j = n - 1 - i
        smaller = ordered[i]
        larger = ordered[j]
        score = smaller + larger
        # The answer is the largest score, which may come from any pair.
        best = max(best, score)
    return best
