def count_pairs_with_sum(nums: list[int], target: int) -> int:
    seen = {}
    count = 0
    for x in nums:
        # Earlier copies of the partner each make a pair with this position.
        count += seen.get(target - x, 0)
        # Recorded after the lookup, so a value never pairs with itself.
        seen[x] = seen.get(x, 0) + 1
    return count
