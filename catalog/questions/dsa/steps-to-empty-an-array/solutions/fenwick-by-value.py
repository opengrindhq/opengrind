def count_operations_to_empty_array(nums: list[int]) -> int:
    n = len(nums)
    # tree[i] (1-based) holds how many elements still present fall in its block of positions.
    tree = [0] * (n + 1)
    for i in range(1, n + 1):
        tree[i] += 1
        parent = i + (i & -i)
        if parent <= n:
            tree[parent] += tree[i]

    def remaining_before(i: int) -> int:
        # Elements still present among the first i positions.
        total = 0
        while i > 0:
            total += tree[i]
            i -= i & -i
        return total

    def remove_at(pos: int) -> None:
        i = pos + 1
        while i <= n:
            tree[i] -= 1
            i += i & -i

    order = sorted(range(n), key=lambda pos: nums[pos])
    front = 0  # position of the element at the front, counted from the original array
    operations = 0
    for pos in order:
        if pos >= front:
            rotations = remaining_before(pos) - remaining_before(front)
        else:
            rotations = remaining_before(n) - remaining_before(front) + remaining_before(pos)
        operations += rotations + 1
        remove_at(pos)
        front = pos + 1
    return operations
