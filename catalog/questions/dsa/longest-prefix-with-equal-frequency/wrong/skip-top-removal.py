def longest_equal_prefix(nums):
    count = {}
    by_count = {}
    top = 0
    best = 0
    for i, x in enumerate(nums):
        c = count.get(x, 0)
        if c:
            by_count[c] -= 1
        count[x] = c + 1
        by_count[c + 1] = by_count.get(c + 1, 0) + 1
        top = max(top, c + 1)
        n = i + 1
        if top == 1 or (by_count.get(1, 0) == 1 and by_count[top] * top == n - 1):
            best = n
    return best
