def num_moves_stones(a, b, c):
    x, y, z = sorted((a, b, c))
    most = z - x - 2
    if z - x == 2:
        least = 0
    elif y - x == 1 or z - y == 1:
        least = 1
    else:
        least = 2
    return [least, most]
