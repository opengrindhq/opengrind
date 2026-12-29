from itertools import count


def min_operations(nums: list[int], x: int, y: int) -> int:
    gap = x - y  # what a pick takes on top of the y every number loses
    for k in count():
        base = k * y  # k operations take this off every number
        picks = 0
        for v in nums:
            rem = v - base
            if rem > 0:
                picks += -(-rem // gap)  # round up: a leftover of 1 still costs a pick
        if picks <= k:
            return k
