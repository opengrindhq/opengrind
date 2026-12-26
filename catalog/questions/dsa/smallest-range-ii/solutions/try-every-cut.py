def smallest_range_ii(nums: list[int], k: int) -> int:
    values = sorted(nums)
    # Every number moving the same way leaves the spread unchanged.
    no_cut = values[-1] - values[0]
    best = no_cut
    for ups in range(1, len(values)):
        # The first `ups` numbers go up by k, and the rest go down by k.
        moved = [v + k for v in values[:ups]] + [v - k for v in values[ups:]]
        low = min(moved)
        high = max(moved)
        spread = high - low
        best = min(best, spread)
    return best
