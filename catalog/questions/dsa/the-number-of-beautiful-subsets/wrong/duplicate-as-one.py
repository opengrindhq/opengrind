from collections import defaultdict


def beautiful_subsets(nums: list[int], k: int) -> int:
    # Wrong on purpose: each distinct value counts once, so its repeated copies are never picked apart.
    chains = defaultdict(list)
    for value in sorted(set(nums)):
        chains[value % k].append(value)
    answer = 1
    for values in chains.values():
        left_out, picked = 1, 0
        previous = None
        for value in values:
            ways = 1
            if previous is not None and previous + k == value:
                new_picked = left_out * ways
            else:
                new_picked = (left_out + picked) * ways
            left_out, picked = left_out + picked, new_picked
            previous = value
        answer *= left_out + picked
    return answer - 1
