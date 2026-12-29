def min_cover_sum(nums: list[int]) -> int:
    n = len(nums)
    INF = float('inf')

    # Smallest total for nums[lo..hi] as a straight line. A forced end must be picked.
    def path(lo: int, hi: int, first_forced: bool, last_forced: bool) -> int:
        # pick: the smallest total so far if this number is picked. leave: if it is left out.
        pick = nums[lo]
        leave = INF if first_forced else 0
        for i in range(lo + 1, hi + 1):
            value = nums[i]
            cheaper = min(pick, leave)
            pick, leave = cheaper + value, pick
        return pick if last_forced else min(pick, leave)

    # First number picked: the rest is a line with free ends.
    rest = path(1, n - 1, False, False)
    with_first = nums[0] + rest
    # First number left out: both its neighbours, the ends of the line, must be picked.
    without_first = path(1, n - 1, True, True)
    return min(with_first, without_first)
