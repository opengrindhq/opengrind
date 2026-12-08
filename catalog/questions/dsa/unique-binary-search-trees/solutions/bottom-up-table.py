def num_trees(n: int) -> int:
    ways = [1] + [0] * n
    for size in range(1, n + 1):
        for left in range(size):
            ways[size] += ways[left] * ways[size - 1 - left]
    return ways[n]
