def count_operations_to_empty_array(nums: list[int]) -> int:
    # Wrong on purpose: counts every position the front passes, including positions already removed.
    n = len(nums)
    position = {value: i for i, value in enumerate(nums)}
    front = 0
    operations = 0
    for value in sorted(nums):
        p = position[value]
        if p >= front:
            operations += p - front
        else:
            operations += n - front + p
        operations += 1
        front = p + 1
    return operations
