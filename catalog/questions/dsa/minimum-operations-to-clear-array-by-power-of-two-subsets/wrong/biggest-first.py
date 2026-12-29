from itertools import combinations


def biggest_group(here: list[int], squares: list[int]) -> list[int]:
    for size in range(len(here), 0, -1):
        for group in combinations(here, size):
            total = sum(squares[i] for i in group)
            if total > 0 and total & (total - 1) == 0:
                return list(group)
    return []


def min_operations(nums: list[int]) -> int:
    # Wrong on purpose: always removes the biggest allowed group, even when it holds numbers another one needs.
    squares = [value * value for value in nums]
    here = list(range(len(nums)))
    operations = 0
    while here:
        group = biggest_group(here, squares)
        if not group:
            return -1
        total = sum(squares[i] for i in group)
        here = [i for i in here if i not in group]
        operations += 1
    return operations
