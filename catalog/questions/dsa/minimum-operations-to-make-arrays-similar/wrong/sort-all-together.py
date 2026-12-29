def make_similar(nums, target):
    # Wrong on purpose: values of both parities are sorted together, as if any value could turn into any other.
    start = sorted(nums)
    goal = sorted(target)
    total = 0
    for have, want in zip(start, goal):
        gap = abs(have - want)
        total += gap
    return total // 4
