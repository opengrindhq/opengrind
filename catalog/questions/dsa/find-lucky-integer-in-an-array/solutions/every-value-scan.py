def find_lucky(arr: list[int]) -> int:
    best = -1
    for x in arr:
        if x > best:
            count = sum(1 for y in arr if y == x)
            if count == x:
                best = x
    return best
