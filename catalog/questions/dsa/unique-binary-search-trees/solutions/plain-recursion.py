def num_trees(n: int) -> int:
    if n <= 1:
        return 1
    total = 0
    for left in range(n):
        total += num_trees(left) * num_trees(n - 1 - left)
    return total
