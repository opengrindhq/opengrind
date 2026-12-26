def number_of_pairs(nums: list[int]) -> list[int]:
    # Wrong on purpose: a value that repeats is counted as one pair, however many copies it has.
    counts: dict[int, int] = {}
    for value in nums:
        counts[value] = counts.get(value, 0) + 1
    pairs = sum(1 for count in counts.values() if count >= 2)
    return [pairs, len(nums) - 2 * pairs]
