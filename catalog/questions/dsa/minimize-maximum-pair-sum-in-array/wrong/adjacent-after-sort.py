def min_pair_sum(nums: list[int]) -> int:
    # Wrong on purpose: sorts, then pairs neighbours, which leaves the largest values together.
    ordered = sorted(nums)
    return max(ordered[i] + ordered[i + 1] for i in range(0, len(ordered), 2))
