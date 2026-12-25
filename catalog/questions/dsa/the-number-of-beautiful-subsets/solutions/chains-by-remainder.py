from collections import defaultdict


def beautiful_subsets(nums: list[int], k: int) -> int:
    copies = defaultdict(int)
    for x in nums:
        copies[x] += 1
    # Values exactly k apart share a remainder, so each remainder gets its own line, smallest value first.
    chains = defaultdict(list)
    for number in sorted(copies):
        remainder = number % k
        chains[remainder].append(number)
    answer = 1
    for values in chains.values():
        # Groups so far along this line: those without the last value, and those with it.
        left_out, picked = 1, 0
        previous = None
        for value in values:
            # Any non-empty set of this value's positions can be picked.
            ways = (1 << copies[value]) - 1
            so_far = left_out + picked
            clash = previous is not None and previous + k == value
            allowed = left_out if clash else so_far
            left_out, picked = so_far, allowed * ways
            previous = value
        line_total = left_out + picked
        answer *= line_total
    return answer - 1
