def longest_equal_prefix(nums):
    count = {}
    by_count = {}
    top = 0
    best = 0
    for i, x in enumerate(nums):
        size = i + 1
        c = count.get(x, 0)
        if c:
            by_count[c] -= 1
        count[x] = c + 1
        by_count[c + 1] = by_count.get(c + 1, 0) + 1
        top = max(top, c + 1)
        lone = by_count.get(1, 0)
        at_top = by_count[top]
        under = top - 1
        below = by_count.get(under, 0)
        with_lone = 1 + at_top * top       # one value once, the rest at the top count
        with_top = top + below * under     # one value at the top count, the rest one below
        # drop: the count of the value that gives up a copy, 0 when none can
        if top == 1 or (lone == 1 and with_lone == size):
            drop = 1
        elif at_top == 1 and with_top == size:
            drop = top
        else:
            drop = 0
        if drop > 0:
            best = size
    return best
