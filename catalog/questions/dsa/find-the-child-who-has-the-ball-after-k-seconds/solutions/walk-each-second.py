def number_of_child(n: int, k: int) -> int:
    child, step = 0, 1
    for second in range(1, k + 1):
        child += step
        if child == 0 or child == n - 1:
            step = -step
    return child
