NEG = -(10**15)


def merge(left, right):
    # Each node holds f[x][y] as (00, 01, 10, 11): the best sum over its segment where x says whether the first
    # element is picked and y whether the last one is. Two neighbours may not both be picked at the seam.
    l00, l01, l10, l11 = left
    r00, r01, r10, r11 = right
    return (
        max(NEG, l00 + r00, l00 + r10, l01 + r00),
        max(NEG, l00 + r01, l00 + r11, l01 + r01),
        max(NEG, l10 + r00, l10 + r10, l11 + r00),
        max(NEG, l10 + r01, l10 + r11, l11 + r01),
    )


def best_picks_sum_after_updates(nums: list[int], queries: list[list[int]]) -> int:
    MOD = 10**9 + 7
    size = 1
    while size < len(nums):
        size *= 2
    # Padding leaves hold 0; picking a 0 never helps, so the answer is unchanged.
    tree = [(0, NEG, NEG, 0)] * (2 * size)
    for i, v in enumerate(nums):
        tree[size + i] = (0, NEG, NEG, v)
    for node in range(size - 1, 0, -1):
        tree[node] = merge(tree[2 * node], tree[2 * node + 1])
    total = 0
    for pos, value in queries:
        node = size + pos
        tree[node] = (0, NEG, NEG, value)
        node //= 2
        while node:
            tree[node] = merge(tree[2 * node], tree[2 * node + 1])
            node //= 2
        total = (total + max(tree[1])) % MOD
    return total
