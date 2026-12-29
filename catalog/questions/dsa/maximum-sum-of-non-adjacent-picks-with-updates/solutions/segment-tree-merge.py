NEG = float("-inf")  # stands in for "no such choice"


def merge(left, right):
    # Each node holds four best sums for its stretch, by which of its two ends are picked:
    # (neither, last only, first only, both). At the cut, left's last and right's first may not both be picked.
    l_none, l_last, l_first, l_both = left
    r_none, r_last, r_first, r_both = right
    return (
        max(l_none + r_none, l_none + r_first, l_last + r_none),
        max(l_none + r_last, l_none + r_both, l_last + r_last),
        max(l_first + r_none, l_first + r_first, l_both + r_none),
        max(l_first + r_last, l_first + r_both, l_both + r_last),
    )


def best_picks_sum_after_updates(nums: list[int], queries: list[list[int]]) -> int:
    MOD = 10**9 + 7
    size = 1
    while size < len(nums):
        size *= 2
    # The children of a node are at 2 * node and 2 * node + 1; the leaves start at size.
    # Padding leaves hold 0; picking a 0 never helps, so the answer is unchanged.
    tree = [None] * (2 * size)
    for i in range(size):
        v = nums[i] if i < len(nums) else 0
        tree[size + i] = (0, NEG, NEG, v)
    for node in range(size - 1, 0, -1):
        left, right = tree[2 * node], tree[2 * node + 1]
        joined = merge(left, right)
        tree[node] = built = joined
    total = 0
    for pos, value in queries:
        node = size + pos
        # best: the best sum of this node's stretch; at the top, of the whole list.
        tree[node], best = (0, NEG, NEG, value), max(0, value)
        while node > 1:
            node //= 2
            left, right = tree[2 * node], tree[2 * node + 1]
            tree[node] = merge(left, right)
            best = max(tree[node])
        total = (total + best) % MOD
    return total
