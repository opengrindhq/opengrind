from collections import deque


def count_operations_to_empty_array(nums: list[int]) -> int:
    queue = deque(nums)
    operations = 0
    for smallest in sorted(nums):
        while queue[0] != smallest:
            queue.rotate(-1)
            operations += 1
        queue.popleft()
        operations += 1
    return operations
