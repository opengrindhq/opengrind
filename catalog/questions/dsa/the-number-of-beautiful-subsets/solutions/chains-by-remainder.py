from collections import defaultdict


def beautiful_subsets(nums: list[int], k: int) -> int:
    copies = defaultdict(int)
    for x in nums:
        copies[x] += 1
    chains = defaultdict(list)
    for value in sorted(copies):
        chains[value % k].append(value)
    answer = 1
    for values in chains.values():
        # Ways so far along this line: the last value is left out, or it is picked.
        left_out, picked = 1, 0
        previous = None
        for value in values:
            # Any non-empty set of this value's positions can be picked.
            ways = (1 << copies[value]) - 1
            if previous is not None and previous + k == value:
                new_picked = left_out * ways
            else:
                new_picked = (left_out + picked) * ways
            left_out, picked = left_out + picked, new_picked
            previous = value
        answer *= left_out + picked
    return answer - 1
