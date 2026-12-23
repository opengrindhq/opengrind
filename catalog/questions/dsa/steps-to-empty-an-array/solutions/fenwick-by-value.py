def build_tree(n: int) -> list[int]:
    # tree[i] (1-based) counts the numbers left in block i: the last `size` of the first i spots.
    tree = [0] * (n + 1)
    for i in range(1, n + 1):
        tree[i] += 1
        size = i & -i
        parent = i + size
        if parent <= n:
            tree[parent] += tree[i]
    return tree


def count_operations_to_empty_array(nums: list[int]) -> int:
    n = len(nums)
    tree = build_tree(n)

    def remaining_before(i: int) -> int:
        # Numbers still present among the first i spots.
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
    front = 0  # the spot the front has reached, counted in the original array
    operations = 0
    for pos in order:
        before_front = remaining_before(front)
        before_pos = remaining_before(pos)
        if pos >= front:
            rotations = before_pos - before_front
        else:
            remaining = remaining_before(n)
            rotations = remaining - before_front + before_pos
        operations += rotations + 1
        remove_at(pos)
        front = pos + 1
    return operations
