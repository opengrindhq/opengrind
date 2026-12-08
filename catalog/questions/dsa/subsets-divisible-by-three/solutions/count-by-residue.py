def count_groups(nums: list[int]) -> int:
    counts = [0, 0, 0]
    for value in nums:
        counts[value % 3] += 1
    c0, c1, c2 = counts
    pairs = c0 * (c0 - 1) // 2 + c1 * c2
    triples = c0 * (c0 - 1) * (c0 - 2) // 6 + c1 * (c1 - 1) * (c1 - 2) // 6 + c2 * (c2 - 1) * (c2 - 2) // 6 + c0 * c1 * c2
    return pairs + triples
