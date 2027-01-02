def max_squared_index_sum(x: list[int]) -> int:
    order = sorted(x, reverse=True)
    total = 0
    for i in range(len(order)):
        gap = order[i] - i
        square = gap * gap
        total += square
    return total
