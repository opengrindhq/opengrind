def longest_equal_prefix(nums):
    count = {}
    best = 0
    for i, x in enumerate(nums):
        size = i + 1
        count[x] = count.get(x, 0) + 1
        for v in count:
            left = set()  # the different counts left after one copy of v goes
            for value, c in count.items():
                if value == v:
                    c -= 1
                if c > 0:
                    left.add(c)
            if len(left) <= 1:
                best = size
                break
    return best
