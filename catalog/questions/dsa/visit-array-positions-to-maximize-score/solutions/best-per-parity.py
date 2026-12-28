def max_score(nums: list[int], x: int) -> int:
    # best[p] is the highest score of a walk that ends on a value of parity p (0 even, 1 odd).
    NEG = float("-inf")  # no walk ends on this parity yet
    best = [NEG, NEG]
    best[nums[0] % 2] = nums[0]
    answer = nums[0]
    for j in range(1, len(nums)):
        p = nums[j] % 2
        # Come from the same parity for free, or from the other parity and pay x.
        stay, other = best[p], best[1 - p]
        cross = other - x
        here = max(stay, cross) + nums[j]
        best[p] = max(best[p], here)
        answer = max(answer, here)
    return answer
