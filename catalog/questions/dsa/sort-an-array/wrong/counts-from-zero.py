def sort_array(nums):
    # Wrong on purpose: each value is counted at its own index, which only works when values start at zero.
    counts = [0] * 50001
    for v in nums:
        counts[v] += 1
    out = []
    for v in range(50001):
        out += [v] * counts[v]
    return out
