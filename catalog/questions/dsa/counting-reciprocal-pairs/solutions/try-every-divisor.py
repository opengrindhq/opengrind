def count_pairs(n: int) -> int:
    square = n * n
    count = 0
    for d in range(1, square + 1):
        if square % d == 0:
            count += 1  # one more pair: the x and y below
            partner = square // d
            x = n + d
            y = n + partner
    return count
