def min_moves(nums: list[int], limit: int) -> int:
    n = len(nums)
    pairs = n // 2
    sums = []
    firsts = []
    lasts = []
    for i in range(pairs):
        low, high = sorted((nums[i], nums[n - 1 - i]))
        now = low + high
        # One move keeps one value and sets the other to anything from 1 to limit.
        first = low + 1  # keep the low value, set the other to 1
        last = high + limit  # keep the high value, set the other to limit
        sums.append(now)
        firsts.append(first)
        lasts.append(last)
    best = 2 * pairs
    for total in range(2, 2 * limit + 1):
        # A pair costs 0 when it makes the total now, 1 when one move can make it, and 2 otherwise.
        costs = [0 if s == total else 1 if f <= total <= l else 2 for s, f, l in zip(sums, firsts, lasts)]
        cost = sum(costs)
        best = min(best, cost)
    return best
