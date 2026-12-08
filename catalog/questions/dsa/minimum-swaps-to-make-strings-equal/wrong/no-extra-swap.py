def minimum_swap(s1: str, s2: str) -> int:
    # Wrong on purpose: a leftover pair with one of each kind is charged nothing.
    x_over_y = 0
    y_over_x = 0
    for a, b in zip(s1, s2):
        if a == "x" and b == "y":
            x_over_y += 1
        elif a == "y" and b == "x":
            y_over_x += 1
    if (x_over_y + y_over_x) % 2:
        return -1
    return x_over_y // 2 + y_over_x // 2
