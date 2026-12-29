def minimum_swap(s1: str, s2: str) -> int:
    top = list(s1)
    bottom = list(s2)
    x_over_y = []
    y_over_x = []
    for i in range(len(top)):
        if top[i] == "x" and bottom[i] == "y":
            x_over_y.append(i)
        elif top[i] == "y" and bottom[i] == "x":
            y_over_x.append(i)
    if (len(x_over_y) + len(y_over_x)) % 2:
        return -1

    swaps = 0
    for kind in (x_over_y, y_over_x):
        for k in range(1, len(kind), 2):
            first, second = kind[k - 1], kind[k]
            top[first], bottom[second] = bottom[second], top[first]
            swaps += 1

    if len(x_over_y) % 2:
        first, second = x_over_y[-1], y_over_x[-1]
        top[first], bottom[first] = bottom[first], top[first]
        swaps += 1
        top[first], bottom[second] = bottom[second], top[first]
        swaps += 1
    return swaps
