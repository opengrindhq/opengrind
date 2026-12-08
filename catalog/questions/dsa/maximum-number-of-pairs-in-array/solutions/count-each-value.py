def number_of_pairs(nums: list[int]) -> list[int]:
    counts: dict[int, int] = {}
    for value in nums:
        counts[value] = counts.get(value, 0) + 1
    pairs = sum(count // 2 for count in counts.values())
    leftover = sum(count % 2 for count in counts.values())
    return [pairs, leftover]
