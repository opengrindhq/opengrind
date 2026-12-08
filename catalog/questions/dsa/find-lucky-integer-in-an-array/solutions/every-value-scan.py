def find_lucky(arr: list[int]) -> int:
    best = -1
    for x in arr:
        if x > best and sum(1 for y in arr if y == x) == x:
            best = x
    return best
