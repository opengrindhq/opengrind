def find_the_distance_value(arr1: list[int], arr2: list[int], d: int) -> int:
    count = 0
    for x in arr1:
        if all(abs(x - y) > d for y in arr2):
            count += 1
    return count
