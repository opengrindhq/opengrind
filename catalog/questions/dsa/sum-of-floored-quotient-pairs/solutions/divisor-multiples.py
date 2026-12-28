MOD = 10**9 + 7


def sum_of_floored_pairs(nums):
    top = max(nums)
    count = [0] * (top + 2)
    for x in nums:
        count[x] += 1
    # at_least[m]: how many numbers are at least m
    at_least = [0] * (top + 2)
    for m in range(top, 0, -1):
        above = at_least[m + 1]
        at_least[m] = above + count[m]
    total = 0
    for d in range(1, top + 1):
        copies = count[d]
        if copies == 0:
            continue
        # x // d is how many multiples of d are at most x, so all the quotients by d
        # add up to the numbers that reach each multiple.
        s = 0
        for multiple in range(d, top + 1, d):
            reached = at_least[multiple]
            s += reached
        share = copies * s
        total += share
    return total % MOD
