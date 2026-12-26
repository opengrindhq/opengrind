def count_fence_ways(n, k):
    if n == 1:
        return k  # one post has no last two posts to compare
    others = k - 1  # the colours that differ from the post before
    # Two posts. same: the last two match. diff: the last two differ. total: both together.
    same, diff, total = k, k * others, k * k
    for post in range(3, n + 1):
        same = diff  # a match is allowed only after two posts that differ
        diff = total * others  # a different colour is always allowed
        total = same + diff
    return total
