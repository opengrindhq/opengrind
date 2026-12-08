def max_score(nums: list[int], x: int) -> int:
    # best[p] is the highest score of a walk that ends on a value of parity p (0 even, 1 odd).
    NEG = -10**18
    best = [NEG, NEG]
    best[nums[0] % 2] = nums[0]
    answer = nums[0]
    for v in nums[1:]:
        p = v % 2
        # Come from the same parity for free, or from the other parity and pay x.
        here = v + max(best[p], best[1 - p] - x)
        best[p] = max(best[p], here)
        answer = max(answer, here)
    return answer
