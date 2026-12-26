def count_pairs_with_sum(nums: list[int], target: int) -> int:
    seen = {}  # value -> copies so far
    count = 0
    for x in nums:
        partner = target - x
        # Each earlier copy of the partner makes one pair with this position.
        matches = seen.get(partner, 0)
        count += matches
        # The value joins the table only after the lookup, so it never pairs with itself.
        seen[x] = seen.get(x, 0) + 1
    return count
