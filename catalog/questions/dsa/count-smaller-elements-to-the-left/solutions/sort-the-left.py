def count_smaller_left(arr: list[int], k: int) -> int:
    target = arr[k]
    left = sorted(arr[:k])
    count = 0
    for value in left:
        if value >= target:
            break
        count += 1
    return count
