def min_operations(arr: list[int]) -> int:
    best = len(arr)
    for target in set(arr):
        best = min(best, sum(1 for x in arr if x != target))
    return best
