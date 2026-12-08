def count_occurrences(arr: list[int], target: int) -> int:
    count = 0
    for v in arr:
        if v == target:
            count += 1
    return count
