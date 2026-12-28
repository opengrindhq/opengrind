def max_score(nums: list[int], x: int) -> int:
    # best[j] is the highest score of a walk that ends at position j.
    best = [nums[0]]
    for j in range(1, len(nums)):
        # The score each earlier position arrives with, after losing x if the parity changes.
        arrive = [best[i] - (x if nums[i] % 2 != nums[j] % 2 else 0) for i in range(j)]
        before = max(arrive)
        here = before + nums[j]
        best.append(here)
    return max(best)
