def count_smaller_left(arr: list[int], k: int) -> int:
    # Wrong on purpose: counts smaller values anywhere in the array, not only before k.
    target = arr[k]
    count = 0
    for value in arr:
        if value < target:
            count += 1
    return count
