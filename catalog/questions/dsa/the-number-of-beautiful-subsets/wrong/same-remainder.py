from collections import defaultdict


def beautiful_subsets(nums: list[int], k: int) -> int:
    # Wrong on purpose: any two values with the same remainder are treated as clashing.
    copies = defaultdict(int)
    for x in nums:
        copies[x] += 1
    chains = defaultdict(list)
    for value in sorted(copies):
        chains[value % k].append(value)
    answer = 1
    for values in chains.values():
        left_out, picked = 1, 0
        previous = None
        for value in values:
            ways = (1 << copies[value]) - 1
            if previous is not None and previous % k == value % k:
                new_picked = left_out * ways
            else:
                new_picked = (left_out + picked) * ways
            left_out, picked = left_out + picked, new_picked
            previous = value
        answer *= left_out + picked
    return answer - 1
