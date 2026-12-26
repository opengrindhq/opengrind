def min_operations(arr: list[int]) -> int:
    best = len(arr)
    for target in set(arr):
        # One operation for each element that is not the target yet.
        cost = sum(1 for x in arr if x != target)
        best = min(best, cost)
    return best
