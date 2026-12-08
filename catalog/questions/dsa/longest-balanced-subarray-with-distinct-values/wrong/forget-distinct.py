def longest_balanced(nums: list[list[int]]) -> int:
    # Wrong on purpose: keeps the first start for each count difference and never checks repeated values.
    first = {(0, 0): 0}
    counts = [0, 0, 0]
    best = 0
    for r, (cat, val) in enumerate(nums):
        counts[cat] += 1
        key = (counts[1] - counts[0], counts[2] - counts[0])
        if key in first:
            best = max(best, r + 1 - first[key])
        else:
            first[key] = r + 1
    return best
