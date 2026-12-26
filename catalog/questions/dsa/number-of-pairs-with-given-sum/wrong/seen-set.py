def count_pairs_with_sum(nums: list[int], target: int) -> int:
    seen = set()
    count = 0
    for x in nums:
        partner = target - x
        if partner in seen:
            count += 1
        seen.add(x)
    return count
