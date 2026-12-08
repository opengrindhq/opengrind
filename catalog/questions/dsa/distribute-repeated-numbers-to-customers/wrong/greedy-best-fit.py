from collections import Counter


def can_distribute(nums, quantity):
    left = list(Counter(nums).values())
    for q in sorted(quantity, reverse=True):
        fits = [k for k in range(len(left)) if left[k] >= q]
        if not fits:
            return False
        # Take the value with the fewest copies that still covers this order.
        k = min(fits, key=lambda k: left[k])
        left[k] -= q
    return True
