def min_pair_sum(nums: list[int]) -> int:
    # Wrong on purpose: sorts, then pairs neighbours, which leaves the largest values together.
    ordered = sorted(nums)
    half = len(ordered) // 2
    best = 0
    for i in range(0, len(ordered), 2):
        smaller = ordered[i]
        larger = ordered[i + 1]
        score = smaller + larger
        best = max(best, score)
    return best
