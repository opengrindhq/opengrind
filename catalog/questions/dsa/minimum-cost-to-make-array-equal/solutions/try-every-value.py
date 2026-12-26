def min_cost(nums, cost):
    best = None
    for target in set(nums):
        # What each position pays: its price for every step it is away from the target.
        pieces = [weight * abs(value - target) for value, weight in zip(nums, cost)]
        total = sum(pieces)
        if best is None or total < best:
            best = total
    return best
