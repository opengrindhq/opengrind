def count_fair_pairs(nums: list[int], lower: int, upper: int) -> int:
    values = sorted(nums)

    def at_most(limit: int) -> int:
        # Pairs whose sum is at most limit. The two ends walk inward.
        lo, hi, total = 0, len(values) - 1, 0
        while lo < hi:
            partners = hi - lo  # every position after lo, up to hi
            pair_sum = values[lo] + values[hi]
            if pair_sum <= limit:
                # Within the limit with the largest partner, so within it with every partner.
                total += partners
                lo += 1
            else:
                hi -= 1
        return total

    up_to_upper = at_most(upper)
    below_lower = at_most(lower - 1)
    return up_to_upper - below_lower
