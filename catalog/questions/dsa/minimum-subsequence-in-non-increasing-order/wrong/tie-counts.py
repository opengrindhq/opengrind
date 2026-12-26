def min_subsequence(nums: list[int]) -> list[int]:
    total = sum(nums)
    ordered = sorted(nums, reverse=True)
    picked = []
    kept = 0
    for value in ordered:
        picked.append(value)
        kept += value
        rest = total - kept
        if kept >= rest:
            break
    return picked
