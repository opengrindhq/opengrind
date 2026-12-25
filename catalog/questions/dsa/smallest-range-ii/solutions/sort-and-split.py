def smallest_range_ii(nums: list[int], k: int) -> int:
    values = sorted(nums)
    n = len(values)
    # Every number moving the same way leaves the spread unchanged.
    no_cut = values[-1] - values[0]
    best = no_cut
    # At every cut the smallest number goes up and the largest goes down.
    first_up = values[0] + k
    last_down = values[-1] - k
    for ups in range(1, n):
        # The first `ups` numbers go up by k, and the rest go down by k.
        last_up = values[ups - 1] + k
        first_down = values[ups] - k
        low = min(first_up, first_down)
        high = max(last_up, last_down)
        spread = high - low
        best = min(best, spread)
    return best
