from itertools import count


def smallest_unreachable_or(nums):
    for target in count(1):
        fits = [v for v in nums if v | target == target]
        made = 0
        for v in fits:
            made |= v
        if made != target:
            return target
