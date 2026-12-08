def count_smaller_left(arr: list[int], k: int) -> int:
    target = arr[k]
    count = 0
    for i in range(k):
        if arr[i] < target:
            count += 1
    return count
