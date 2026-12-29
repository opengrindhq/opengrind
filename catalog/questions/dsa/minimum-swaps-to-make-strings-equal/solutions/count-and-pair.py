def minimum_swap(s1: str, s2: str) -> int:
    x_over_y = 0
    y_over_x = 0
    for i in range(len(s1)):
        top = s1[i]
        bottom = s2[i]
        if top == "x" and bottom == "y":
            x_over_y += 1
        elif top == "y" and bottom == "x":
            y_over_x += 1

    total = x_over_y + y_over_x
    if total % 2:
        return -1
    pair_swaps = x_over_y // 2 + y_over_x // 2
    leftover_swaps = 2 * (x_over_y % 2)
    return pair_swaps + leftover_swaps
