def num_trees(n: int) -> int:
    ways = [1] + [0] * n  # an empty side has one shape
    for size in range(1, n + 1):
        for root in range(1, size + 1):
            left = root - 1  # values smaller than the root
            right = size - root  # values larger than the root
            trees = ways[left] * ways[right]
            ways[size] += trees
    return ways[n]
