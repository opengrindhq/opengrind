def make_similar(nums, target):
    # Wrong on purpose: values of both parities are sorted together, as if any value could turn into any other.
    gap = sum(abs(x - y) for x, y in zip(sorted(nums), sorted(target)))
    return gap // 4
