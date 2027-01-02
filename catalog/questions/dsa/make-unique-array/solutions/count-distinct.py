def min_removals(arr: list[int]) -> int:
    seen: set[int] = set()
    for i in range(len(arr)):
        value = arr[i]
        seen.add(value)  # adding a value that is already there changes nothing
    return len(arr) - len(seen)
