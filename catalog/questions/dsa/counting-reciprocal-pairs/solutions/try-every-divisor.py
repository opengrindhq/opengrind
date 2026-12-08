def count_pairs(n: int) -> int:
    square = n * n
    count = 0
    for d in range(1, square + 1):
        if square % d == 0:
            count += 1
    return count
