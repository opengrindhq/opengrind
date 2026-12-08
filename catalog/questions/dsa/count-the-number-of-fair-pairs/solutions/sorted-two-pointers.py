def count_fair_pairs(nums: list[int], lower: int, upper: int) -> int:
    values = sorted(nums)

    def at_most(limit: int) -> int:
        # Pairs whose sum is at most limit. The two ends walk inward.
        lo, hi, total = 0, len(values) - 1, 0
        while lo < hi:
            if values[lo] + values[hi] <= limit:
                total += hi - lo  # values[lo] pairs with every value from lo + 1 up to hi
                lo += 1
            else:
                hi -= 1
        return total

    return at_most(upper) - at_most(lower - 1)
