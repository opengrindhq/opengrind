def num_of_unplaced_fruits(fruits: list[int], baskets: list[int]) -> int:
    n = len(baskets)
    size = 1
    while size < n:
        size *= 2
    # tree[node] holds the largest free capacity under node. Leaves hold the baskets, and 0 once taken.
    tree = [0] * (2 * size)
    tree[size:size + n] = baskets
    for node in range(size - 1, 0, -1):
        tree[node] = max(tree[2 * node], tree[2 * node + 1])
    unplaced = 0
    for fruit in fruits:
        if tree[1] < fruit:
            unplaced += 1
            continue
        # Walk down to the leftmost basket that can hold this fruit type.
        node = 1
        while node < size:
            node = 2 * node if tree[2 * node] >= fruit else 2 * node + 1
        tree[node] = 0
        node //= 2
        while node >= 1:
            tree[node] = max(tree[2 * node], tree[2 * node + 1])
            node //= 2
    return unplaced
