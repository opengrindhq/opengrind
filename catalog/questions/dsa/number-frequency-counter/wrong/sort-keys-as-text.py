def count_frequencies(nums: list[int]) -> list[str]:
    # Wrong on purpose: the keys are sorted as text, not as numbers.
    counts = {}
    for x in nums:
        counts[x] = counts.get(x, 0) + 1
    return [str(k) + '->' + str(counts[k]) for k in sorted(counts, key=str)]
