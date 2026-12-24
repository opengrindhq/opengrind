def num_trees(n: int) -> int:
    if n <= 1:
        return 1  # an empty side and a single value have one shape each
    total = 0
    for root in range(1, n + 1):
        left = root - 1  # values smaller than the root
        right = n - root  # values larger than the root
        left_ways = num_trees(left)
        right_ways = num_trees(right)
        trees = left_ways * right_ways
        total += trees
    return total
