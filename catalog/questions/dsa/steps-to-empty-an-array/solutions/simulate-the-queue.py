from collections import deque


def count_operations_to_empty_array(nums: list[int]) -> int:
    queue = deque(nums)
    operations = 0
    for smallest in sorted(nums):
        rotations = 0
        while queue[0] != smallest:
            queue.rotate(-1)
            rotations += 1
        queue.popleft()
        operations += rotations + 1
    return operations
