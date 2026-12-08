def count_groups(nums: list[int]) -> int:
    # Wrong on purpose: triples whose three numbers share a remainder are left out.
    counts = [0, 0, 0]
    for value in nums:
        counts[value % 3] += 1
    c0, c1, c2 = counts
    pairs = c0 * (c0 - 1) // 2 + c1 * c2
    return pairs + c0 * c1 * c2
