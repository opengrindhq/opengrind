def longest_equal_prefix(nums):
    count = {}
    best = 0
    for i, x in enumerate(nums):
        count[x] = count.get(x, 0) + 1
        good = False
        for v in count:
            left = {c - (value == v) for value, c in count.items()} - {0}
            if len(left) <= 1:
                good = True
                break
        if not good:
            break
        best = i + 1
    return best
