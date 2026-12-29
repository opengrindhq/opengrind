from bisect import bisect_right


def maximum_coins(coins, k):
    stretches = sorted(coins)
    starts = [stretch[0] for stretch in stretches]
    full = [0]  # full[j]: all the coins in the first j stretches
    lefts = {1}
    for start, end, count in stretches:
        held = count * (end - start + 1)
        full.append(full[-1] + held)
        ending = max(1, end - k + 1)
        lefts.add(start)
        lefts.add(ending)

    def coins_up_to(bag):
        j = bisect_right(starts, bag) - 1  # the last stretch that starts by this bag
        if j < 0:
            return 0
        first, last, each = stretches[j]
        return full[j] + each * (min(bag, last) - first + 1)

    best = 0
    for left in lefts:
        right = left + k - 1
        through = coins_up_to(right)
        before = coins_up_to(left - 1)
        total = through - before
        best = max(best, total)
    return best
