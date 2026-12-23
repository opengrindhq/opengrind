def count_occurrences(arr: list[int], target: int) -> int:
    count = 0
    for i, value in enumerate(arr):
        if value == target:
            count += 1
    return count
